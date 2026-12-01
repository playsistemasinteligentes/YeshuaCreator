"""Exercise only gateway route preparation with synthetic profiles/files."""
import json
import os
from pathlib import Path
import subprocess
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
SOURCE = (ROOT / 'infra/docker/deploy.sh').read_text()
START = SOURCE.index('prepare_agent_oauth_routes() {')
FUNCTION = SOURCE[START:SOURCE.index('\n}\n', START) + 3]


@unittest.skipIf(os.name == 'nt', 'Production gateway uses Bash/Linux.')
class AgentOAuthRoutesTests(unittest.TestCase):
    def setUp(self):
        self.workspace = tempfile.TemporaryDirectory(prefix='agent-oauth-routes-')
        self.addCleanup(self.workspace.cleanup)
        self.root = Path(self.workspace.name)
        (self.root / 'nginx/routes').mkdir(parents=True)
        (self.root / 'nginx/conf.d').mkdir()
        self.route = self.root / 'nginx/routes/15-agent-oauth.conf'
        self.template = self.route.with_suffix('.conf.disabled')
        self.template.write_bytes((ROOT / 'infra/Shared/DockerCompose/nginx/routes/15-agent-oauth.conf.disabled').read_bytes())
        self.operational = self.root / 'nginx/routes/30-operational-intelligence.conf'
        self.original_operational = (ROOT / 'infra/Shared/DockerCompose/nginx/routes/30-operational-intelligence.conf').read_bytes()
        self.operational.write_bytes(self.original_operational)
        self.https = self.root / 'nginx/conf.d/20-https.conf'

    def prepare(self, profile=None):
        environment = dict(os.environ)
        environment.pop('YESHUA_CENTRAL_AGENT_OAUTH_JSON', None)
        environment['SHARED_DIR'] = str(self.root)
        if profile is not None:
            environment['YESHUA_CENTRAL_AGENT_OAUTH_JSON'] = profile
        result = subprocess.run(['bash', '-euo', 'pipefail', '-c', FUNCTION + '\nprepare_agent_oauth_routes'],
                                env=environment, capture_output=True, text=True, timeout=10)
        self.assertEqual(self.original_operational, self.operational.read_bytes())
        self.assertNotIn('synthetic-private-key-marker', result.stdout + result.stderr)
        return result

    def test_disabled_or_absent_profile_removes_only_oauth_route(self):
        for profile in (None, '', '{}', '{"Enabled":false}'):
            with self.subTest(profile=profile):
                self.route.write_text('previous oauth route')
                self.assertEqual(0, self.prepare(profile).returncode)
                self.assertFalse(self.route.exists())
                self.assertTrue(self.template.exists())

    def test_enabled_profile_reconciles_template_idempotently_and_disable_rolls_back_route(self):
        self.https.write_text('HTTPS validated by prepare_https_config fixture')
        profile = json.dumps({'Enabled': True, 'SigningPrivateKeyPem': 'synthetic-private-key-marker'})
        for _ in range(2):
            self.assertEqual(0, self.prepare(profile).returncode)
            self.assertEqual(self.template.read_bytes(), self.route.read_bytes())
        self.assertEqual(0, self.prepare('{"Enabled":false}').returncode)
        self.assertFalse(self.route.exists())

    def test_enabled_without_validated_https_or_template_fails_before_mutation(self):
        for https in (False, True):
            with self.subTest(https=https):
                if https:
                    self.https.write_text('validated HTTPS fixture')
                    self.template.unlink()
                self.route.write_text('previous oauth route')
                self.assertNotEqual(0, self.prepare('{"Enabled":true}').returncode)
                self.assertEqual('previous oauth route', self.route.read_text())

    def test_malformed_profile_fails_closed_without_disclosing_or_changing_routes(self):
        for profile in ('synthetic-private-key-marker', '[]', 'null', '{"Enabled":"true"}',
                        '{"Enabled":1}', '{"Enabled":null}'):
            with self.subTest(profile=profile):
                self.route.write_text('previous oauth route')
                self.assertNotEqual(0, self.prepare(profile).returncode)
                self.assertEqual('previous oauth route', self.route.read_text())

    def test_public_entry_prepares_oauth_after_https_and_before_nginx(self):
        start = SOURCE.index('deploy_gateway() {')
        gateway = SOURCE[start:SOURCE.index('\n}\n', start)]
        self.assertLess(gateway.index('prepare_https_config'), gateway.index('prepare_agent_oauth_routes'))
        self.assertLess(gateway.index('prepare_agent_oauth_routes'), gateway.index('docker compose up -d nginx'))
        self.assertLess(gateway.index('nginx -t'), gateway.index('nginx -s reload'))


if __name__ == '__main__':
    unittest.main()
