import io
import json
import os
import subprocess
import sys
import tempfile
import time
import unittest
import urllib.error
import zipfile
from pathlib import Path
from unittest.mock import patch

ROOT = Path(__file__).resolve().parents[3]
sys.path.insert(0, str(ROOT / 'infra/Memorias/DockerCompose/media-renderer'))
from app import direct_download, download_cli, portability, recovery, tasks
from app.video_download import DownloadLimits, VideoDownloadError, VideoIdentity

VIDEO = 'abcdefghijk'
CHANNEL = 'UC' + 'a' * 22
IDENTITY = VideoIdentity(VIDEO, CHANNEL)
RESOURCE = 'youtube.unlisted_videos'
SCOPE = portability.SCOPE_PREFIX + RESOURCE
SIGNED = 'https://storage.googleapis.com/export-test/part.zip?secret=never-print'


class Response(io.BytesIO):
    def __init__(self, body, headers=None):
        super().__init__(body)
        self.headers = headers or {}


class Opener:
    def __init__(self, responses):
        self.responses = list(responses)
        self.requests = []

    def open(self, request, timeout):
        self.requests.append(request)
        item = self.responses.pop(0)
        if isinstance(item, Exception):
            raise item
        return Response(json.dumps(item).encode() if isinstance(item, dict) else item)


def archive(*, channel=CHANNEL, media=True, name=None, csv_only=False):
    buffer = io.BytesIO()
    with zipfile.ZipFile(buffer, 'w', zipfile.ZIP_DEFLATED) as output:
        output.writestr('YouTube/videos.csv', f'Video ID,Channel ID,Title\n{VIDEO},{channel},Example\n')
        # Other CSV exports may reference this video without declaring its channel.
        output.writestr('YouTube/text.csv', f'Video ID,Description\n{VIDEO},Example\n')
        if media and not csv_only:
            output.writestr(name or f'YouTube/{VIDEO}.mp4', b'synthetic-video')
    return buffer.getvalue()


class DirectDownloadTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.directory = Path(self.temp.name)

    def test_rejects_urls_invalid_ids_and_private_before_network(self):
        for video, channel in [('https://youtube.com/watch?v=x', CHANNEL), (VIDEO, '../channel'), ('x;whoami', CHANNEL)]:
            with self.assertRaises(VideoDownloadError): VideoIdentity(video, channel)
        with patch.object(direct_download, '_run') as run:
            with self.assertRaises(VideoDownloadError) as error:
                direct_download.download_video(VideoIdentity(VIDEO, CHANNEL, 'private'), self.directory)
            self.assertEqual('authentication_required', error.exception.code)
            run.assert_not_called()

    def _fake_run(self, command, directory, output, deadline, limits):
        if '--dump-single-json' in command:
            output.write_text(json.dumps({'id': VIDEO, 'channel_id': CHANNEL, 'duration': 2, 'filesize': 20}))
        else:
            (directory / 'source.mp4').write_bytes(b'video')

    def test_checks_identity_and_uses_only_canonical_single_video_without_browser_credentials(self):
        with patch.object(direct_download, '_run', side_effect=self._fake_run) as run:
            video = direct_download.download_video(IDENTITY, self.directory, expected_duration=2)
        self.assertEqual(b'video', video.read_bytes())
        self.assertFalse((self.directory / 'metadata.json').exists())
        self.assertEqual(2, run.call_count)
        for call in run.call_args_list:
            command = call.args[0]
            self.assertIn('--ignore-config', command)
            self.assertIn('--no-plugin-dirs', command)
            self.assertIn('--no-cookies', command)
            self.assertNotIn('--cookies-from-browser', command)
            self.assertEqual(f'https://www.youtube.com/watch?v={VIDEO}', command[-1])

    def test_wrong_channel_and_excess_duration_stop_before_media_download(self):
        for changed in ({'channel_id': 'UC' + 'b' * 22}, {'duration': 500}):
            def fake(command, directory, output, deadline, limits):
                output.write_text(json.dumps({'id': VIDEO, 'channel_id': CHANNEL, 'duration': 2, **changed}))
            with patch.object(direct_download, '_run', side_effect=fake) as run:
                with self.assertRaises(VideoDownloadError):
                    direct_download.download_video(IDENTITY, self.directory, expected_duration=2)
                self.assertEqual(1, run.call_count)

    def test_subprocess_timeout_and_disk_budget_terminate_the_child(self):
        for code, source in [('timeout', 'import time;time.sleep(5)'),
                             ('too_large', "from pathlib import Path;import time;Path('source.mp4.part').write_bytes(b'x'*4096);time.sleep(5)")]:
            with self.subTest(code=code):
                (self.directory / 'source.mp4.part').unlink(missing_ok=True)
                started = time.monotonic()
                with self.assertRaises(VideoDownloadError) as error:
                    direct_download._run([sys.executable, '-c', source], self.directory, self.directory / 'out',
                                         time.monotonic() + (0.3 if code == 'timeout' else 3), DownloadLimits(max_bytes=1024))
                self.assertEqual(code, error.exception.code)
                self.assertLess(time.monotonic() - started, 4)

    def test_external_errors_never_expose_signed_urls_or_paths(self):
        with self.assertRaises(VideoDownloadError) as error:
            direct_download._run([sys.executable, '-c', "import sys;sys.stderr.write('HTTP 429 https://example.test/?token=secret');sys.exit(1)"],
                                 self.directory, self.directory / 'out', time.monotonic() + 5, DownloadLimits())
        self.assertEqual('rate_limited', error.exception.code)
        self.assertNotIn('secret', str(error.exception))


class PortabilityTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.directory = Path(self.temp.name)

    def client(self, *responses, **kwargs):
        self.opener = Opener(responses)
        return portability.PortabilityClient('not-an-upload-token', [SCOPE], RESOURCE, opener=self.opener, **kwargs)

    def test_requires_separate_portability_grant_before_io(self):
        for scopes in ([], ['https://www.googleapis.com/auth/youtube.upload'], [SCOPE, 'openid']):
            with self.assertRaises(VideoDownloadError):
                portability.PortabilityClient('token', scopes, RESOURCE)

    def test_real_api_contract_uses_post_once_then_get_and_does_not_print_signed_urls(self):
        client = self.client({'archiveJobId': 'job_123'}, {'state': 'COMPLETE', 'urls': [SIGNED]})
        self.assertEqual('job_123', client.initiate())
        status = client.state('job_123')
        first, second = self.opener.requests
        self.assertEqual('https://dataportability.googleapis.com/v1/portabilityArchive:initiate', first.full_url)
        self.assertEqual({'resources': [RESOURCE]}, json.loads(first.data))
        self.assertEqual('POST', first.get_method())
        self.assertEqual('GET', second.get_method())
        self.assertIn('archiveJobs/job_123/portabilityArchiveState', second.full_url)
        self.assertNotIn('secret', repr(status))
        self.assertNotIn('secret', json.dumps(status.summary()))

    def test_pending_returns_without_poll_loop_or_download(self):
        client = self.client({'state': 'IN_PROGRESS'})
        with self.assertRaises(VideoDownloadError) as error:
            client.download_video('job', IDENTITY, self.directory)
        self.assertEqual('api_pending', error.exception.code)
        self.assertEqual(1, len(self.opener.requests))
        self.assertEqual([], list(self.directory.iterdir()))

    def test_extracts_bound_video_with_streaming_and_no_bearer_on_signed_request(self):
        client = self.client({'state': 'COMPLETE', 'urls': [SIGNED]}, archive())
        video = client.download_video('job', IDENTITY, self.directory)
        self.assertEqual(b'synthetic-video', video.read_bytes())
        self.assertEqual('Bearer not-an-upload-token', self.opener.requests[0].get_header('Authorization'))
        self.assertIsNone(self.opener.requests[1].get_header('Authorization'))
        self.assertEqual(['source.mp4'], [p.name for p in self.directory.iterdir()])

    def test_matches_metadata_and_media_across_separate_archive_parts(self):
        media = io.BytesIO()
        with zipfile.ZipFile(media, 'w') as output: output.writestr(f'{VIDEO}.mp4', b'video')
        client = self.client({'state': 'COMPLETE', 'urls': [SIGNED, SIGNED]}, archive(csv_only=True), media.getvalue())
        self.assertEqual(b'video', client.download_video('job', IDENTITY, self.directory).read_bytes())

    def test_foreign_channels_traversal_and_unknown_media_names_are_rejected(self):
        for data in (archive(channel='UC' + 'b' * 22), archive(name=f'../../{VIDEO}.mp4'), archive(name='just-a-title.mp4')):
            with tempfile.TemporaryDirectory() as directory:
                client = self.client({'state': 'COMPLETE', 'urls': [SIGNED]}, data)
                with self.assertRaises(VideoDownloadError): client.download_video('job', IDENTITY, Path(directory))

    def test_download_budget_applies_even_without_content_length(self):
        client = self.client({'state': 'COMPLETE', 'urls': [SIGNED]}, b'x' * 256, limits=DownloadLimits(max_bytes=128))
        with self.assertRaises(VideoDownloadError) as error: client.download_video('job', IDENTITY, self.directory)
        self.assertEqual('too_large', error.exception.code)

    def test_rejects_non_google_urls_redirects_and_mismatched_job(self):
        for url in ('http://storage.googleapis.com/test', 'https://127.0.0.1/video', 'https://storage.googleapis.com.evil.test/x', 'file:///tmp/video'):
            with self.subTest(url=url):
                client = self.client({'state': 'COMPLETE', 'urls': [url]})
                with self.assertRaises(VideoDownloadError): client.state('job')
        client = self.client({'state': 'COMPLETE', 'urls': [SIGNED], 'name': 'archiveJobs/another/portabilityArchiveState'})
        with self.assertRaises(VideoDownloadError): client.state('job')
        with self.assertRaises(VideoDownloadError): portability._NoRedirect().redirect_request(None, None, 302, '', {}, 'https://evil.test')

    def test_http_denials_are_sanitized_and_do_not_reinitiate_exports(self):
        for http, expected in ((401, 'api_authorization'), (403, 'api_denied'), (429, 'rate_limited')):
            client = self.client(urllib.error.HTTPError(SIGNED, http, 'secret-token', {}, None))
            with self.assertRaises(VideoDownloadError) as error: client.initiate()
            self.assertEqual(expected, error.exception.code)
            self.assertNotIn('secret', str(error.exception))
            self.assertEqual(1, len(self.opener.requests))

    def test_cli_uses_stdin_for_token_and_pending_has_distinct_exit_code(self):
        arguments = ['api-download', '--resource', RESOURCE, '--job-id', 'job', '--video-id', VIDEO, '--channel-id', CHANNEL,
                     '--publication-id', '3', '--fps', '30', '--total-frames', '60']
        with patch.dict(os.environ, {'STORAGE_ROOT': str(self.directory)}), patch('sys.stdin', io.StringIO(json.dumps({'accessToken': 'secret', 'scopes': [SCOPE]}))), patch('sys.stdout', new_callable=io.StringIO) as out, patch.object(download_cli, 'PortabilityClient') as client:
            client.return_value.download_video.side_effect = VideoDownloadError('api_pending')
            self.assertEqual(75, download_cli.main(arguments))
            self.assertNotIn('secret', out.getvalue())
            self.assertEqual([], list(self.directory.rglob('video.mp4')))
            self.assertEqual([], list(self.directory.rglob('.download-*')))

    def test_recovery_task_returns_sanitized_download_failure_via_existing_queue(self):
        with patch.object(tasks, 'recover_photos', side_effect=VideoDownloadError('rate_limited')), patch.object(tasks, 'publish_render_result') as publish:
            result = tasks.recover_photos_task.run('job', {'ManifestPath': 'manifest'})
        self.assertEqual('VideoDownload:rate_limited', result['error']['type'])
        publish.assert_called_once_with(result, recovery=True)

    def test_api_cli_materializes_only_after_validation_and_preserves_existing_file(self):
        args=download_cli.parser().parse_args(['api-download','--resource',RESOURCE,'--job-id','job',
            '--video-id',VIDEO,'--channel-id',CHANNEL,'--publication-id','3','--fps','30','--total-frames','60'])
        credentials={'accessToken':'not-a-real-token','scopes':[SCOPE]}
        def downloaded(job,identity,directory):
            video=directory/'source.mp4';video.write_bytes(b'approved-video');return video
        with patch.dict(os.environ,{'STORAGE_ROOT':str(self.directory)}), patch.object(download_cli,'PortabilityClient') as client:
            client.return_value.download_video.side_effect=downloaded
            with patch.object(download_cli,'_validate_video',side_effect=ValueError('wrong duration')):
                with self.assertRaises(ValueError): download_cli.execute(args,credentials)
            self.assertFalse((self.directory/'volatile/memorias/publicacoes/3/video.mp4').exists())
            with patch.object(download_cli,'_validate_video') as validate:
                result=download_cli.execute(args,credentials)
                validate.assert_called_once()
            video=self.directory/result['storageKey']
            self.assertEqual(b'approved-video',video.read_bytes())
            client.return_value.download_video.reset_mock()
            with self.assertRaises(VideoDownloadError): download_cli.execute(args,credentials)
            client.return_value.download_video.assert_not_called()
            self.assertEqual(b'approved-video',video.read_bytes())
            self.assertEqual([],list(self.directory.rglob('.download-*')))


if __name__ == '__main__': unittest.main()
