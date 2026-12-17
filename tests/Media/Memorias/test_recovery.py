import copy
import json
import os
import shutil
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch

from PIL import Image

ROOT = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(ROOT / "infra/Memorias/DockerCompose/media-renderer"))
from app import recovery, tasks
from app.celery_app import celery_app

FFMPEG = os.environ.get("FFMPEG_BINARY") or shutil.which("ffmpeg")


class RecoveryTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory(prefix="memorias-recovery-")
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.env = patch.dict(os.environ, {"STORAGE_ROOT": str(self.root), "FFMPEG_BINARY": FFMPEG or "ffmpeg"})
        self.env.start(); self.addCleanup(self.env.stop)
        self.request_id = "a" * 32
        self.key = f"volatile/memorias/publicacoes/3/recovery/{self.request_id}/manifest.json"
        self.source = "volatile/memorias/publicacoes/3/video.mp4"
        self.output = f"volatile/memorias/photos/7/12/{self.request_id}-9.jpg"
        self.manifest = {"version": 1, "albumId": 5, "publicationId": 3, "tenantId": 7, "userId": 8,
                         "sourceVideoStorageKey": self.source, "fps": 30, "totalFrames": 60,
                         "photos": [{"photoId": 9, "uploadId": 12, "previousKey": "missing.jpg",
                                     "outputStorageKey": self.output, "frame": 30, "rotation": 0}]}
        (self.root / self.source).parent.mkdir(parents=True)
        (self.root / self.source).write_bytes(b"placeholder")
        self.write_manifest()

    def write_manifest(self):
        path = self.root / self.key
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(json.dumps(self.manifest), encoding="utf-8")

    def test_rejects_foreign_destinations_frames_rotations_and_source_before_ffmpeg(self):
        for name, mutate in [
            ("tenant", lambda m: m.update(tenantId=99)),
            ("source", lambda m: m.update(sourceVideoStorageKey="volatile/memorias/publicacoes/99/video.mp4")),
            ("escape", lambda m: m["photos"][0].update(outputStorageKey="../../outside.jpg")),
            ("frame", lambda m: m["photos"][0].update(frame=60)),
            ("rotation", lambda m: m["photos"][0].update(rotation=45)),
            ("duplicate", lambda m: m["photos"].append(copy.deepcopy(m["photos"][0]))),
        ]:
            with self.subTest(name=name), patch.object(recovery.subprocess, "run") as run:
                original = copy.deepcopy(self.manifest)
                mutate(self.manifest); self.write_manifest()
                with self.assertRaises(ValueError): recovery.recover_photos(self.key)
                run.assert_not_called(); self.manifest = original

    def test_video_must_preserve_captured_duration_with_valid_rate(self):
        for duration, rate in [(2, "30/1"), (2, "24/1"), (5, "30/1"), (2, "0/0")]:
            response = subprocess.CompletedProcess([], 0, json.dumps({"streams": [{"duration": str(duration), "avg_frame_rate": rate, "width": 1920, "height": 1080}]}).encode())
            with self.subTest(duration=duration, rate=rate), patch.object(recovery.subprocess, "run", return_value=response):
                if duration == 2 and rate in ("30/1", "24/1"): recovery._validate_video(Path("video.mp4"), 30, 60)
                else:
                    with self.assertRaises(ValueError): recovery._validate_video(Path("video.mp4"), 30, 60)

    def test_recovery_uses_existing_celery_early_ack_policy_and_own_routes(self):
        self.assertFalse(tasks.recover_photos_task.acks_late)
        self.assertFalse(tasks.recover_photos_task.reject_on_worker_lost)
        self.assertEqual("media.album.photos.recover", celery_app.conf.task_routes["app.tasks.recover_photos"]["routing_key"])
        with patch.object(tasks, "recover_photos", return_value={"outputStorageKey": self.key}), patch.object(tasks, "publish_render_result") as publish:
            result = tasks.recover_photos_task.run("correlation", {"ManifestPath": self.key})
        self.assertEqual("media.album.photos.recover.completed", result["status"])
        publish.assert_called_once_with(result, recovery=True)

    def test_failure_returns_once_without_retry(self):
        with patch.object(tasks, "recover_photos", side_effect=OSError("private internal path")), patch.object(tasks, "publish_render_result") as publish:
            result = tasks.recover_photos_task.run("correlation", {"ManifestPath": self.key})
        self.assertEqual("media.album.photos.recover.failed", result["status"])
        self.assertNotIn("private internal path", json.dumps(result)); publish.assert_called_once()

    def test_missing_video_downloads_bound_source_temporarily_in_same_recovery_task(self):
        (self.root / self.source).unlink()
        self.manifest['youtubeSource'] = {'provider':'direct','videoId':'abcdefghijk','channelId':'UC'+'a'*22,'privacy':'unlisted'}
        self.write_manifest()
        def download(identity,directory,**kwargs):
            self.assertEqual('abcdefghijk',identity.video_id)
            self.assertEqual(2,kwargs['expected_duration'])
            video=directory/'source.webm';video.write_bytes(b'synthetic');return video
        with patch.object(recovery,'download_video',side_effect=download) as remote, patch.object(recovery,'_recover_from_source',return_value={'photoCount':1}) as extract:
            self.assertEqual({'photoCount':1},recovery.recover_photos(self.key))
        remote.assert_called_once()
        self.assertEqual('source.webm',extract.call_args.args[2].name)
        self.assertEqual([],list((self.root/self.key).parent.glob('.download-*')))

    def test_invalid_photo_prevents_even_attempting_remote_download(self):
        (self.root/self.source).unlink()
        self.manifest['youtubeSource']={'provider':'direct','videoId':'abcdefghijk','channelId':'UC'+'a'*22,'privacy':'unlisted'}
        self.manifest['photos'][0]['outputStorageKey']='../../escape.jpg';self.write_manifest()
        with patch.object(recovery,'download_video') as remote:
            with self.assertRaises(ValueError): recovery.recover_photos(self.key)
            remote.assert_not_called()

    def test_transcoded_rate_uses_captured_time_for_both_downloaded_and_exported_video(self):
        response=subprocess.CompletedProcess([],0,json.dumps({'streams':[{'duration':'2','avg_frame_rate':'25/1','width':1920,'height':1080}]}).encode())
        with patch.object(recovery.subprocess,'run',return_value=response):
            recovery._validate_video(Path('video'),30,60)

    @unittest.skipUnless(FFMPEG, "FFmpeg is required for extraction")
    def test_extracts_requested_frame_reverses_rotation_and_never_overwrites(self):
        # Video sintetico de quadrantes. O parser de ffprobe e testado separadamente acima.
        image = Image.new("RGB", (160, 120), "red")
        for x in range(80, 160):
            for y in range(120): image.putpixel((x, y), (0, 240, 0))
        source_photo = self.root / "source.png"; image.save(source_photo)
        subprocess.run([FFMPEG, "-hide_banner", "-loglevel", "error", "-y", "-loop", "1", "-i", str(source_photo),
                        "-vf", "hflip,vflip", "-t", "2", "-r", "30", "-c:v", "libx264", "-pix_fmt", "yuv420p",
                        "-threads", "1", str(self.root / self.source)], check=True, capture_output=True)
        self.manifest["photos"][0]["rotation"] = 180; self.write_manifest()
        with patch.object(recovery, "_validate_video"):
            result = recovery.recover_photos(self.key)
        self.assertEqual(1, result["photoCount"])
        with Image.open(self.root / self.output) as recovered:
            left, right = recovered.getpixel((30, 60)), recovered.getpixel((130, 60))
            self.assertGreater(left[0], 200); self.assertGreater(right[1], 200)
        before = (self.root / self.output).read_bytes()
        with patch.object(recovery, "_validate_video"), patch.object(recovery.subprocess, "run") as run:
            recovery.recover_photos(self.key)
            run.assert_not_called()
        self.assertEqual(before, (self.root / self.output).read_bytes())


if __name__ == "__main__": unittest.main()
