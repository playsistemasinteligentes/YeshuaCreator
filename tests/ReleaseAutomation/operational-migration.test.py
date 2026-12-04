"""Run the real Shared entry with fixture commands, never real Docker services."""
import json
import os
from pathlib import Path
import shutil
import subprocess
import tempfile
import unittest


@unittest.skipUnless(os.name == 'posix' and shutil.which('bash'), 'Requires Bash')
class OperationalMigrationDeployTests(unittest.TestCase):
    def deploy(self, fail_migration=False):
        root = Path(__file__).resolve().parents[2]
        with tempfile.TemporaryDirectory(prefix='yeshua-migration-') as directory:
            base = Path(directory)
            shared = base / 'infra/Shared/DockerCompose'
            (shared / 'observability/grafana/dashboards').mkdir(parents=True)
            agent = shared / 'operational-intelligence'
            (agent / 'security').mkdir(parents=True)
            for path in [agent / 'install-host-disk-diagnostics.sh', agent / 'security/install-agent-security.sh']:
                path.write_text('exit 0\n')
            (base / 'infra/deploy-bridge').mkdir(parents=True)
            (base / 'infra/deploy-bridge/install.sh').write_text('exit 0\n')
            (base / 'infra/docker').mkdir(parents=True)
            (base / 'infra/docker/load-deploy-env.sh').write_text('yeshua_prepare_business_catalog() { :; }\n')
            commands = base / 'commands'
            commands.mkdir()
            calls = base / 'calls.jsonl'
            docker = commands / 'docker'
            docker.write_text('#!/usr/bin/env python3\nimport json,os,sys\n'
                              'with open(os.environ["CALLS"],"a") as f: f.write(json.dumps(sys.argv[1:])+"\\n")\n'
                              'if sys.argv[1:3]==["compose","run"] and os.environ.get("FAIL_MIGRATION")=="1": sys.exit(23)\n')
            docker.chmod(0o755)
            source = (root / 'infra/Shared/DockerCompose/deploy.sh').read_text()
            source = source.replace('/root/YeshuaCreator', str(base)).replace('/root/YeshuaStorage', str(base / 'storage'))
            # Host-socket checks are unrelated to this fixture's command ordering.
            source = source.replace('[[ ! -S /var/run/docker.sock ]]', 'false')
            source = source.replace("$(stat -c '%g' /var/run/docker.sock)", '123')
            script = shared / 'deploy.sh'
            script.write_text(source)
            env = dict(os.environ, PATH=str(commands) + ':' + os.environ['PATH'], CALLS=str(calls),
                       FAIL_MIGRATION='1' if fail_migration else '0', YESHUA_BUILD_SHARED='1',
                       YESHUA_SETUP_SQL_ACCESS='0', YESHUA_DOCKER_SOCKET_GID='123')
            result = subprocess.run(['bash', str(script)], env=env, capture_output=True, text=True, timeout=15)
            return result, [json.loads(line) for line in calls.read_text().splitlines()]

    def test_migrates_after_build_and_before_replacing_the_api(self):
        result, calls = self.deploy()
        self.assertEqual(0, result.returncode, result.stderr)
        build = next(i for i,c in enumerate(calls) if c[:2] == ['compose','build'])
        migration = next(i for i,c in enumerate(calls) if c[:2] == ['compose','run'])
        runtime = next(i for i,c in enumerate(calls) if c[:2] == ['compose','up'] and 'operational-intelligence' in c)
        self.assertLess(build, migration)
        self.assertLess(migration, runtime)
        self.assertIn('/app/migration/Yeshua.OperationalIntelligence.Migration.dll', calls[migration])
        self.assertIn('--no-deps', calls[migration])
        self.assertIn('--entrypoint', calls[migration])

    def test_migration_failure_prevents_replacing_the_api(self):
        result, calls = self.deploy(True)
        self.assertEqual(23, result.returncode)
        self.assertFalse(any(c[:2] == ['compose','up'] and 'operational-intelligence' in c for c in calls))


if __name__ == '__main__':
    unittest.main()
