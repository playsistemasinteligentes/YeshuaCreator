"""Download sem a YouTube Data API, restrito ao ID/canal capturados na publicacao."""
import json
import math
import os
import shutil
import signal
import subprocess
import sys
import time
from pathlib import Path

from app.video_download import DownloadLimits, VideoDownloadError, VideoIdentity


def download_video(identity: VideoIdentity, directory: Path, *, limits=DownloadLimits(), expected_duration=None) -> Path:
    if identity.privacy == "private":
        raise VideoDownloadError("authentication_required")
    directory = Path(directory).resolve()
    directory.mkdir(parents=True, exist_ok=True)
    deadline = time.monotonic() + limits.timeout_seconds
    # Biblioteca fixada no Docker. Configuracoes, plugins, cookies e componentes
    # remotos nao sao herdados da maquina ou do navegador do operador.
    command = [sys.executable, "-m", "yt_dlp", "--ignore-config", "--no-plugin-dirs", "--no-cache-dir",
               "--no-playlist", "--no-warnings", "--quiet", "--no-progress", "--no-cookies",
               "--socket-timeout", str(limits.socket_seconds), "--retries", "0", "--fragment-retries", "0",
               "--extractor-retries", "0", "--concurrent-fragments", "1", "--max-filesize", str(limits.max_bytes),
               "--use-extractors", "youtube", "--format", "bv[height<=2160][fps<=60]/b[height<=2160][fps<=60]",
               "--match-filters", f"id = {identity.video_id} & channel_id = {identity.channel_id} & !is_live"]
    runtime = os.environ.get("YTDLP_JS_RUNTIME", "node")
    if runtime not in ("node", "deno"):
        raise VideoDownloadError("dependency_missing")
    command += ["--js-runtimes", runtime]
    url = f"https://www.youtube.com/watch?v={identity.video_id}"
    metadata_path = directory / "metadata.json"
    _run(command + ["--skip-download", "--dump-single-json", "--", url], directory, metadata_path, deadline, limits)
    if not metadata_path.is_file() or metadata_path.stat().st_size > 2 * 1024 * 1024:
        raise VideoDownloadError("unavailable")
    try:
        metadata = json.loads(metadata_path.read_text(encoding="utf-8"))
    except (ValueError, OSError):
        raise VideoDownloadError("unavailable") from None
    if metadata.get("id") != identity.video_id or metadata.get("channel_id") != identity.channel_id:
        raise VideoDownloadError("identity_mismatch")
    duration = metadata.get("duration")
    if (metadata.get("is_live") or type(duration) not in (int, float) or not math.isfinite(duration) or duration <= 0
            or (expected_duration is not None and abs(duration - expected_duration) > 2)):
        raise VideoDownloadError("identity_mismatch")
    estimated = metadata.get("filesize") or metadata.get("filesize_approx")
    if estimated is not None and (type(estimated) not in (int, float) or not math.isfinite(estimated) or estimated < 0):
        raise VideoDownloadError("unavailable")
    if isinstance(estimated, (int, float)) and estimated > limits.max_bytes:
        raise VideoDownloadError("too_large")
    if shutil.disk_usage(directory).free < (estimated or 0) + 64 * 1024 * 1024:
        raise VideoDownloadError("storage")
    # Metadados de rede (incluindo URLs assinadas internas) nao sao persistidos.
    metadata_path.unlink()
    _run(command + ["--no-continue", "--output", str(directory / "source.%(ext)s"), "--", url],
         directory, directory / "download.stdout", deadline, limits)
    candidates = [directory / f"source.{extension}" for extension in ("mp4", "webm", "mkv")]
    candidates = [path for path in candidates if path.is_file() and not path.is_symlink()]
    if len(candidates) != 1:
        raise VideoDownloadError("unavailable")
    video = candidates[0]
    if not 0 < video.stat().st_size <= limits.max_bytes:
        raise VideoDownloadError("too_large")
    return video


def _run(command, directory, output, deadline, limits):
    try:
        remaining = deadline - time.monotonic()
        if remaining <= 0:
            raise VideoDownloadError("timeout")
        with output.open("wb") as stdout, (directory / "download.stderr").open("wb") as stderr:
            process = subprocess.Popen(command, cwd=directory, stdout=stdout, stderr=stderr, start_new_session=os.name != "nt")
            try:
                while process.poll() is None:
                    if time.monotonic() >= deadline:
                        raise VideoDownloadError("timeout")
                    if shutil.disk_usage(directory).free < 32 * 1024 * 1024:
                        raise VideoDownloadError("storage")
                    if (sum(path.stat().st_size for path in directory.glob("source.*") if path.is_file()) > limits.max_bytes
                            or output.stat().st_size > 2 * 1024 * 1024
                            or (directory / "download.stderr").stat().st_size > 2 * 1024 * 1024):
                        raise VideoDownloadError("too_large")
                    time.sleep(.1)
            finally:
                if process.poll() is None:
                    if os.name != "nt":
                        try: os.killpg(process.pid, signal.SIGKILL)
                        except ProcessLookupError: pass
                    else:
                        process.kill()
                process.wait()
        if process.returncode:
            text = (directory / "download.stderr").read_bytes()[:8192].decode("utf-8", errors="replace").lower()
            code = ("dependency_missing" if "no module named yt_dlp" in text else
                    "rate_limited" if "429" in text or "too many requests" in text else
                    "authentication_required" if any(word in text for word in ("private video", "sign in", "login required")) else
                    "too_large" if "larger than max-filesize" in text else "unavailable")
            raise VideoDownloadError(code)
    except (FileNotFoundError, PermissionError):
        raise VideoDownloadError("dependency_missing") from None
