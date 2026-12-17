"""Extrai uma imagem de cada vez; videos remotos sao temporarios e vinculados ao manifesto."""
import json
import math
import os
import subprocess
import tempfile
from pathlib import Path

from app.render import _storage_path, _record_creation
from app.direct_download import download_video
from app.video_download import VideoIdentity


def recover_photos(manifest_storage_key: str) -> dict:
    root = Path(os.environ.get("STORAGE_ROOT", "/storage")).resolve()
    manifest_path = _storage_path(root, manifest_storage_key)
    with manifest_path.open("r", encoding="utf-8") as stream:
        manifest = json.load(stream)
    parts = manifest_storage_key.replace("\\", "/").split("/")
    if (len(parts) != 7 or parts[:3] != ["volatile", "memorias", "publicacoes"]
            or parts[4] != "recovery" or parts[6] != "manifest.json"
            or parts[3] != str(manifest.get("publicationId")) or len(parts[5]) != 32
            or any(char not in "0123456789abcdef" for char in parts[5])):
        raise ValueError("Manifesto fora da publicacao.")
    if manifest.get("version") != 1:
        raise ValueError("Versao de recuperacao invalida.")
    tenant = manifest.get("tenantId")
    if type(tenant) is not int or tenant <= 0:
        raise ValueError("Tenant invalido.")
    fps, total = manifest.get("fps"), manifest.get("totalFrames")
    photos = manifest.get("photos")
    if (type(fps) is not int or not 1 <= fps <= 240 or type(total) is not int or total <= 0
            or not isinstance(photos, list) or not 1 <= len(photos) <= 1_000_000):
        raise ValueError("Referencias de frames invalidas.")
    source_key = manifest.get("sourceVideoStorageKey", "")
    allowed_source = f"volatile/memorias/publicacoes/{manifest['publicationId']}/"
    if not source_key.startswith(allowed_source) or ".." in source_key.split("/"):
        raise ValueError("Video fora da publicacao.")
    source = _storage_path(root, source_key)
    seen = set()
    # Validar o lote inteiro antes de criar qualquer arquivo.
    for photo in photos:
        identifier, upload = photo.get("photoId"), photo.get("uploadId")
        frame, rotation = photo.get("frame"), photo.get("rotation")
        if (type(identifier) is not int or identifier <= 0 or identifier in seen
                or type(upload) is not int or upload <= 0 or type(frame) is not int or not 0 <= frame < total
                or type(rotation) is not int or rotation not in (0, 90, 180, 270)):
            raise ValueError("Foto ou frame invalido.")
        seen.add(identifier)
        expected = f"volatile/memorias/photos/{tenant}/{upload}/{parts[5]}-{identifier}.jpg"
        if photo.get("outputStorageKey") != expected:
            raise ValueError("Destino fora da foto autorizada.")
    if source.is_file():
        return _recover_from_source(root, photos, source, fps, total, manifest_storage_key)
    remote = manifest.get("youtubeSource")
    if not isinstance(remote, dict) or remote.get("provider") != "direct":
        raise FileNotFoundError("Video local indisponivel.")
    identity = VideoIdentity(remote.get("videoId"), remote.get("channelId"), remote.get("privacy"))
    with tempfile.TemporaryDirectory(prefix=".download-", dir=manifest_path.parent) as directory:
        source = download_video(identity, Path(directory), expected_duration=total / fps)
        return _recover_from_source(root, photos, source, fps, total, manifest_storage_key)


def _recover_from_source(root, photos, source, fps, total, manifest_storage_key):
    _validate_video(source, fps, total)
    for photo in photos:
        output = _storage_path(root, photo["outputStorageKey"])
        output.parent.mkdir(parents=True, exist_ok=True)
        # O mesmo pedido pode ser entregue novamente. Saidas existentes nunca sao sobrescritas.
        if output.is_file():
            continue
        with tempfile.TemporaryDirectory(prefix=".recover-", dir=output.parent) as temp_dir:
            temp = Path(temp_dir) / "frame.jpg"
            inverse = {0: [], 90: ["transpose=cclock"], 180: ["hflip", "vflip"], 270: ["transpose=clock"]}[photo["rotation"]]
            # Seek pelo tempo capturado; -ss como opcao de entrada usa seek preciso durante a transcodificacao.
            command = [os.environ.get("FFMPEG_BINARY", "ffmpeg"), "-hide_banner", "-loglevel", "error", "-nostdin",
                       "-ss", format(photo["frame"] / fps, ".9f"), "-threads", "1", "-protocol_whitelist", "file,pipe", "-i", str(source),
                       "-map", "0:v:0", "-an", "-sn", "-dn"]
            if inverse:
                command += ["-vf", ",".join(inverse)]
            command += ["-filter_threads", "1", "-threads", "1", "-frames:v", "1", "-q:v", "2", str(temp)]
            subprocess.run(command, check=True, capture_output=True, timeout=180)
            if not temp.is_file() or not 0 < temp.stat().st_size <= 25 * 1024 * 1024:
                raise ValueError("Frame solicitado nao foi encontrado no video.")
            _record_creation(temp)
            try:
                os.link(temp, output)  # Publicacao atomica sem overwrite, no mesmo volume.
            except FileExistsError:
                pass
    return {"outputStorageKey": manifest_storage_key, "photoCount": len(photos)}


def _validate_video(source: Path, fps: int, total_frames: int):
    probe = subprocess.run([os.environ.get("FFPROBE_BINARY", "ffprobe"), "-v", "error", "-protocol_whitelist", "file,pipe", "-select_streams", "v:0",
                            "-show_entries", "stream=duration,avg_frame_rate,width,height:format=duration", "-of", "json", str(source)],
                           check=True, capture_output=True, timeout=60)
    data = json.loads(probe.stdout)
    stream = (data.get("streams") or [{}])[0]
    duration = float(stream.get("duration") or data.get("format", {}).get("duration", 0))
    numerator, denominator = (float(value) for value in stream.get("avg_frame_rate", "0/1").split("/"))
    width, height = int(stream.get("width", 0)), int(stream.get("height", 0))
    if width <= 0 or height <= 0 or width * height > 3840 * 2160:
        raise ValueError("A resolucao do MP4 excede os perfis suportados.")
    if (not all(math.isfinite(value) for value in (duration, numerator, denominator))
            or abs(duration - total_frames / fps) > max(0.15, 2 / fps) or denominator <= 0
            or not 1 <= numerator / denominator <= 240):
        raise ValueError("O video nao possui a duracao desta publicacao ou uma taxa de frames valida. Envie o video correto sem edicao.")
