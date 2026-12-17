FROM node:24-bookworm-slim AS downloader-runtime

FROM python:3.11-slim

ENV PYTHONDONTWRITEBYTECODE=1 \
    PYTHONUNBUFFERED=1

RUN apt-get update \
    && apt-get install -y --no-install-recommends ffmpeg \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY --from=downloader-runtime /usr/local/bin/node /usr/local/bin/node
ENV YTDLP_JS_RUNTIME=node

COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt

COPY app ./app

CMD ["celery", "-A", "app.celery_app:celery_app", "worker", "--loglevel=INFO", "--concurrency=1", "-Q", "media.album.render.outbox,media.album.photos.recover.outbox"]
