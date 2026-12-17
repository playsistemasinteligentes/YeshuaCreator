"""Contratos e limites comuns aos dois caminhos de obtencao do video."""
import re
from dataclasses import dataclass


MESSAGES = {
    "invalid_source": "A referencia do video ou do canal e invalida.",
    "identity_mismatch": "O video obtido nao corresponde ao canal e a publicacao solicitados.",
    "unavailable": "O YouTube nao disponibilizou este video para download.",
    "authentication_required": "Este video exige autorizacao adicional do titular do canal.",
    "rate_limited": "O YouTube limitou o acesso. Tente novamente mais tarde.",
    "too_large": "O video ou a exportacao excede o limite de download.",
    "timeout": "A obtencao do video excedeu o tempo permitido.",
    "dependency_missing": "O componente de download nao esta instalado no renderer.",
    "api_authorization": "Autorize a Data Portability API com o escopo de videos correspondente.",
    "api_denied": "O Google recusou a exportacao. Confira autorizacao, regiao e aprovacao do aplicativo.",
    "api_failed": "A exportacao do Google falhou ou foi cancelada.",
    "api_pending": "O Google ainda esta preparando a exportacao. Consulte novamente mais tarde.",
    "invalid_archive": "A exportacao nao contem um video identificavel desta publicacao e canal.",
    "storage": "Nao foi possivel preparar o armazenamento temporario do video.",
}


class VideoDownloadError(Exception):
    def __init__(self, code: str):
        self.code = code
        super().__init__(MESSAGES[code])


@dataclass(frozen=True)
class VideoIdentity:
    video_id: str
    channel_id: str
    privacy: str = "unlisted"

    def __post_init__(self):
        if (not isinstance(self.video_id, str) or not re.fullmatch(r"[A-Za-z0-9_-]{11}", self.video_id)
                or not isinstance(self.channel_id, str) or not re.fullmatch(r"UC[A-Za-z0-9_-]{22}", self.channel_id)
                or self.privacy not in ("private", "unlisted", "public")):
            raise VideoDownloadError("invalid_source")


@dataclass(frozen=True)
class DownloadLimits:
    max_bytes: int = 2 * 1024 * 1024 * 1024
    timeout_seconds: int = 600
    socket_seconds: int = 20
    max_archive_parts: int = 8

    def __post_init__(self):
        if (not 0 < self.max_bytes <= 2 * 1024 * 1024 * 1024
                or not 1 <= self.timeout_seconds <= 1800 or not 1 <= self.socket_seconds <= 60
                or not 1 <= self.max_archive_parts <= 16):
            raise ValueError("Limites de download invalidos.")
