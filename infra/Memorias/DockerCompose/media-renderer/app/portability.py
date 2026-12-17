"""Cliente real da Data Portability API. Nao reutiliza o token de upload do YouTube.

Cada consulta e finita: exportacoes pendentes devolvem seu estado, sem manter
um Celery ocupado durante as horas/dias que a preparacao no Google pode levar.
"""
import csv
import io
import json
import re
import shutil
import stat
import struct
import time
import urllib.error
import urllib.parse
import urllib.request
import zipfile
from dataclasses import dataclass, field
from pathlib import Path, PurePosixPath

from app.video_download import DownloadLimits, VideoDownloadError, VideoIdentity

API_ROOT = "https://dataportability.googleapis.com/v1/"
RESOURCES = {visibility: f"youtube.{visibility}_videos" for visibility in ("private", "unlisted", "public")}
SCOPE_PREFIX = "https://www.googleapis.com/auth/dataportability."


class _NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        raise VideoDownloadError("api_denied")


@dataclass(frozen=True)
class ArchiveState:
    job_id: str
    state: str
    urls: tuple[str, ...] = field(default=(), repr=False)

    def summary(self):
        return {"jobId": self.job_id, "state": self.state, "archiveParts": len(self.urls)}


class PortabilityClient:
    def __init__(self, access_token: str, scopes, resource: str, *, limits=DownloadLimits(), opener=None):
        if (not isinstance(access_token, str) or not 1 <= len(access_token) <= 16384
                or any(char.isspace() for char in access_token) or resource not in RESOURCES.values()
                or not isinstance(scopes, (list, tuple)) or SCOPE_PREFIX + resource not in scopes
                or any(not isinstance(scope, str) or not scope.startswith(SCOPE_PREFIX) for scope in scopes)):
            raise VideoDownloadError("api_authorization")
        self._token, self.resource, self.limits = access_token, resource, limits
        self._opener = opener or urllib.request.build_opener(urllib.request.ProxyHandler({}), _NoRedirect())

    def initiate(self, *, start_time=None, end_time=None) -> str:
        body = {"resources": [self.resource]}
        for key, value in (("startTime", start_time), ("endTime", end_time)):
            if value is not None:
                if not isinstance(value, str) or len(value) > 40:
                    raise VideoDownloadError("invalid_source")
                body[key] = value
        data = self._json("portabilityArchive:initiate", body)
        return _job_id(data.get("archiveJobId"))

    def state(self, job_id: str) -> ArchiveState:
        job_id = _job_id(job_id)
        data = self._json(f"archiveJobs/{job_id}/portabilityArchiveState")
        if data.get("name") not in (None, f"archiveJobs/{job_id}/portabilityArchiveState"):
            raise VideoDownloadError("api_failed")
        state = data.get("state")
        if state not in ("IN_PROGRESS", "COMPLETE", "FAILED", "CANCELLED"):
            raise VideoDownloadError("api_failed")
        urls = data.get("urls", [])
        if not isinstance(urls, list) or len(urls) > self.limits.max_archive_parts:
            raise VideoDownloadError("too_large")
        if state == "COMPLETE" and not urls:
            raise VideoDownloadError("invalid_archive")
        for url in urls:
            _signed_url(url)
        return ArchiveState(job_id, state, tuple(urls) if state == "COMPLETE" else ())

    def download_video(self, job_id: str, identity: VideoIdentity, directory: Path) -> Path:
        if self.resource != RESOURCES[identity.privacy]:
            raise VideoDownloadError("api_authorization")
        state = self.state(job_id)
        if state.state == "IN_PROGRESS":
            raise VideoDownloadError("api_pending")
        if state.state != "COMPLETE":
            raise VideoDownloadError("api_failed")
        directory = Path(directory)
        directory.mkdir(parents=True, exist_ok=True)
        deadline, budget = time.monotonic() + self.limits.timeout_seconds, self.limits.max_bytes
        found_identity, found_video = False, False
        target = directory / "source.mp4"
        for index, url in enumerate(state.urls):
            archive = directory / f"export-{index}.zip"
            try:
                used = self._download_archive(url, archive, budget, deadline)
                budget -= used
                identity_found, video_found = _read_archive(archive, target, identity, self.limits, deadline)
                if found_video and video_found:
                    raise VideoDownloadError("invalid_archive")
                found_identity |= identity_found
                found_video |= video_found
            finally:
                archive.unlink(missing_ok=True)
        if not found_identity or not found_video:
            raise VideoDownloadError("invalid_archive")
        return target

    def _json(self, path, body=None):
        request = urllib.request.Request(API_ROOT + path, data=json.dumps(body).encode() if body is not None else None,
                                         headers={"Authorization": "Bearer " + self._token, "Content-Type": "application/json"})
        try:
            with self._opener.open(request, timeout=self.limits.socket_seconds) as response:
                raw = response.read(2 * 1024 * 1024 + 1)
            if len(raw) > 2 * 1024 * 1024:
                raise VideoDownloadError("api_failed")
            data = json.loads(raw)
            if not isinstance(data, dict):
                raise ValueError()
            return data
        except urllib.error.HTTPError as error:
            code = "api_authorization" if error.code == 401 else "rate_limited" if error.code == 429 else "api_denied"
            raise VideoDownloadError(code) from None
        except (urllib.error.URLError, TimeoutError):
            raise VideoDownloadError("timeout") from None
        except (ValueError, TypeError):
            raise VideoDownloadError("api_failed") from None

    def _download_archive(self, url, target, budget, deadline):
        _signed_url(url)
        # O bearer e enviado somente a API, nunca a URL assinada do arquivo.
        request = urllib.request.Request(url)
        size = 0
        try:
            with self._opener.open(request, timeout=self.limits.socket_seconds) as response, target.open("xb") as output:
                length = response.headers.get("Content-Length")
                if length and (not length.isdigit() or int(length) > budget):
                    raise VideoDownloadError("too_large")
                if shutil.disk_usage(target.parent).free < (int(length) if length else min(budget, 64 * 1024 * 1024)) + 64 * 1024 * 1024:
                    raise VideoDownloadError("storage")
                while True:
                    if time.monotonic() >= deadline:
                        raise VideoDownloadError("timeout")
                    chunk = response.read(64 * 1024)
                    if not chunk:
                        break
                    size += len(chunk)
                    if size > budget:
                        raise VideoDownloadError("too_large")
                    output.write(chunk)
            return size
        except (urllib.error.URLError, TimeoutError):
            raise VideoDownloadError("api_denied") from None


def _job_id(value):
    if not isinstance(value, str) or not re.fullmatch(r"[A-Za-z0-9_-]{1,128}", value):
        raise VideoDownloadError("api_failed")
    return value


def _signed_url(value):
    try:
        url = urllib.parse.urlsplit(value)
        host = url.hostname or ""
        if (url.scheme != "https" or url.username or url.password or url.port not in (None, 443) or url.fragment
                or not (host == "storage.googleapis.com" or host.endswith(".storage.googleapis.com"))):
            raise ValueError()
    except (ValueError, TypeError, AttributeError):
        raise VideoDownloadError("api_denied") from None


def _read_archive(path, target, identity, limits, deadline):
    # Limitar o diretorio central antes de ZipFile materializar a lista em RAM.
    with path.open("rb") as stream:
        stream.seek(max(0, path.stat().st_size - 65557))
        tail = stream.read()
    offset = tail.rfind(b"PK\x05\x06")
    if offset < 0 or len(tail) - offset < 22:
        raise VideoDownloadError("invalid_archive")
    end = struct.unpack_from("<4s4H2LH", tail, offset)
    if not 0 < end[4] <= 50000 or end[5] > 16 * 1024 * 1024:
        raise VideoDownloadError("too_large")
    found_identity, found_video, metadata_bytes = False, False, 0
    try:
        with zipfile.ZipFile(path, allowZip64=False) as archive:
            if len(archive.infolist()) > 50000 or sum(info.file_size for info in archive.infolist()) > 2 * limits.max_bytes:
                raise VideoDownloadError("too_large")
            for info in archive.infolist():
                if time.monotonic() >= deadline:
                    raise VideoDownloadError("timeout")
                name = PurePosixPath(info.filename.replace("\\", "/"))
                if name.is_absolute() or ".." in name.parts or stat.S_ISLNK(info.external_attr >> 16):
                    raise VideoDownloadError("invalid_archive")
                if info.is_dir():
                    continue
                if name.suffix.lower() == ".csv":
                    metadata_bytes += info.file_size
                    if info.file_size > 2 * 1024 * 1024 or metadata_bytes > 8 * 1024 * 1024:
                        raise VideoDownloadError("too_large")
                    with archive.open(info) as member:
                        reader = csv.DictReader(io.StringIO(member.read().decode("utf-8-sig")))
                        if not {"video id", "channel id"}.issubset({str(key).strip().lower() for key in reader.fieldnames or []}):
                            continue
                        for row in reader:
                            row = {str(key).strip().lower(): value for key, value in row.items()}
                            if row.get("video id") == identity.video_id:
                                if row.get("channel id") != identity.channel_id:
                                    raise VideoDownloadError("identity_mismatch")
                                found_identity = True
                elif name.suffix.lower() == ".mp4" and (name.stem == identity.video_id
                        or name.stem.endswith(f"[{identity.video_id}]") or name.stem.endswith(f"-{identity.video_id}")):
                    if found_video or target.exists() or not 0 < info.file_size <= limits.max_bytes:
                        raise VideoDownloadError("invalid_archive")
                    with archive.open(info) as member, target.open("xb") as output:
                        copied = 0
                        while chunk := member.read(64 * 1024):
                            copied += len(chunk)
                            if copied > limits.max_bytes:
                                raise VideoDownloadError("too_large")
                            if time.monotonic() >= deadline:
                                raise VideoDownloadError("timeout")
                            output.write(chunk)
                    found_video = True
    except (zipfile.BadZipFile, RuntimeError, UnicodeError, csv.Error, NotImplementedError):
        raise VideoDownloadError("invalid_archive") from None
    return found_identity, found_video
