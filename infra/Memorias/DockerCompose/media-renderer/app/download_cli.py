"""Entrada operacional dos dois provedores no renderer existente.

Tokens da API entram exclusivamente pelo stdin e nao aparecem nos argumentos,
recibos, manifestos ou resultados. Nenhum comando espera por uma exportacao.
"""
import argparse
import json
import os
import sys
import tempfile
from pathlib import Path

from app.direct_download import download_video
from app.portability import PortabilityClient, RESOURCES
from app.recovery import _validate_video
from app.render import _storage_path, _record_creation
from app.video_download import VideoDownloadError, VideoIdentity


def parser():
    result = argparse.ArgumentParser(description="Obtencao temporaria de video para recuperar fotos do Memorias.")
    actions = result.add_subparsers(dest="action", required=True)
    for name in ("direct", "api-start", "api-status", "api-download"):
        command = actions.add_parser(name)
        if name.startswith("api-"):
            command.add_argument("--resource", choices=list(RESOURCES.values()), required=True)
        if name in ("api-status", "api-download"):
            command.add_argument("--job-id", required=True)
        if name == "api-start":
            command.add_argument("--start-time")
            command.add_argument("--end-time")
        if name in ("direct", "api-download"):
            command.add_argument("--video-id", required=True)
            command.add_argument("--channel-id", required=True)
            command.add_argument("--publication-id", type=int, required=True)
            command.add_argument("--fps", type=int, required=True)
            command.add_argument("--total-frames", type=int, required=True)
            if name == "direct":
                command.add_argument("--visibility", choices=("public", "unlisted"), default="unlisted")
    return result


def execute(arguments, credentials=None):
    client = None
    if arguments.action.startswith("api-"):
        if not isinstance(credentials, dict):
            raise VideoDownloadError("api_authorization")
        client = PortabilityClient(credentials.get("accessToken"), credentials.get("scopes"), arguments.resource)
        if arguments.action == "api-start":
            return {"jobId": client.initiate(start_time=arguments.start_time, end_time=arguments.end_time), "state": "REQUESTED"}
        if arguments.action == "api-status":
            return client.state(arguments.job_id).summary()
    if (not 0 < arguments.publication_id <= 2147483647 or not 1 <= arguments.fps <= 240
            or not 0 < arguments.total_frames <= 2147483647):
        raise VideoDownloadError("invalid_source")
    privacy = arguments.visibility if arguments.action == "direct" else next(k for k, v in RESOURCES.items() if v == arguments.resource)
    identity = VideoIdentity(arguments.video_id, arguments.channel_id, privacy)
    root = Path(os.environ.get("STORAGE_ROOT", "/storage")).resolve()
    key = f"volatile/memorias/publicacoes/{arguments.publication_id}/video.mp4"
    destination = _storage_path(root, key)
    if destination.exists():
        raise VideoDownloadError("storage")
    destination.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(prefix=".download-", dir=destination.parent) as directory:
        if client:
            video = client.download_video(arguments.job_id, identity, Path(directory))
        else:
            video = download_video(identity, Path(directory), expected_duration=arguments.total_frames / arguments.fps)
        _validate_video(video, arguments.fps, arguments.total_frames)
        # Preservar o container MP4 prometido pelo storage do aplicativo.
        if video.suffix.lower() != ".mp4":
            import subprocess
            remuxed = Path(directory) / "normalized.mp4"
            subprocess.run([os.environ.get("FFMPEG_BINARY", "ffmpeg"), "-hide_banner", "-loglevel", "error", "-nostdin",
                            "-protocol_whitelist", "file,pipe", "-i", str(video), "-map", "0:v:0", "-c:v", "copy", "-an", str(remuxed)],
                           check=True, capture_output=True, timeout=120)
            video = remuxed
        _record_creation(video)
        try:
            os.link(video, destination)
        except FileExistsError:
            raise VideoDownloadError("storage") from None
    return {"provider": "api" if client else "direct", "videoId": identity.video_id,
            "publicationId": arguments.publication_id, "storageKey": key, "temporary": True}


def main(argv=None):
    arguments = parser().parse_args(argv)
    try:
        credentials = None
        if arguments.action.startswith("api-"):
            raw = sys.stdin.read(65537)
            if len(raw) > 65536:
                raise VideoDownloadError("api_authorization")
            try:
                credentials = json.loads(raw)
            except ValueError:
                raise VideoDownloadError("api_authorization") from None
        print(json.dumps(execute(arguments, credentials), ensure_ascii=True))
        return 0
    except VideoDownloadError as error:
        print(json.dumps({"error": error.code, "message": str(error)}, ensure_ascii=True))
        return 75 if error.code == "api_pending" else 1
    except Exception:
        print(json.dumps({"error": "failed", "message": "Nao foi possivel obter ou validar o video."}))
        return 1


if __name__ == "__main__":
    raise SystemExit(main())
