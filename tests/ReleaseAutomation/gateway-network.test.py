"""Managed gateway topology, exported trust and OAuth deployment readiness."""
import contextlib
import copy
import importlib.util
import io
import json
import os
from pathlib import Path
import subprocess
import tempfile
import unittest
import urllib.error
from unittest.mock import patch

ROOT = Path(__file__).resolve().parents[2]
SPEC = importlib.util.spec_from_file_location("gateway_network", ROOT / "infra/docker/prepare-gateway-network.py")
gateway = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(gateway)


def network(subnet="172.18.0.0/16", containers=None):
    return {"Name": "yeshua-net", "Driver": "bridge", "IPAM": {"Config": [{"Subnet": subnet}]},
            "Containers": containers or {}}


def shell_function(name):
    for file in ("load-deploy-env.sh", "deploy.sh"):
        source = (ROOT / "infra/docker" / file).read_text()
        if name + "() {" in source:
            start = source.index(name + "() {")
            return source[start:source.index("\n}\n", start) + 3]
    raise AssertionError(name)


class GatewayNetworkTests(unittest.TestCase):
    def test_recreation_keeps_the_same_address_independent_of_other_containers(self):
        snapshots = [network(), network(containers={"old": {"Name": "yeshua-nginx", "IPv4Address": "172.18.0.19/16"}}),
                     network(containers={"new": {"Name": "yeshua-nginx", "IPv4Address": "172.18.255.254/16"},
                                         "app": {"Name": "central-api", "IPv4Address": "172.18.0.20/16"}})]
        self.assertEqual(["172.18.255.254"] * 3, [gateway.gateway_address(item) for item in snapshots])

    def test_fresh_server_derives_its_address_from_the_actual_network(self):
        value = network("192.168.42.0/24")
        value["IPAM"]["Config"][0].update(Gateway="192.168.42.254", AuxiliaryAddresses={"reserved": "192.168.42.253"})
        self.assertEqual("192.168.42.252", gateway.gateway_address(value))

    def test_address_conflict_does_not_silently_change_the_trusted_proxy(self):
        with self.assertRaises(ValueError):
            gateway.gateway_address(network(containers={"other": {"Name": "other-app", "IPv4Address": "172.18.255.254/16"}}))

    def test_public_small_ambiguous_or_nonbridge_networks_are_rejected(self):
        values = [network("203.0.113.0/24"), network("172.18.0.0/31"), network()]
        values[-1]["Driver"] = "overlay"
        ambiguous = network()
        ambiguous["IPAM"]["Config"].append({"Subnet": "192.168.1.0/24"})
        for value in [*values, ambiguous]:
            with self.subTest(value=value), self.assertRaises(ValueError):
                gateway.gateway_address(value)

    def test_existing_network_is_never_recreated(self):
        with patch.object(gateway, "docker", return_value=json.dumps([network()])) as docker:
            self.assertEqual("172.18.255.254", gateway.prepare_network())
        self.assertEqual([("network", "inspect", "yeshua-net")], [call.args for call in docker.call_args_list])

    def test_missing_network_is_created_for_initial_provisioning(self):
        responses = [subprocess.CalledProcessError(1, "inspect"), "", "new-id", json.dumps([network("192.168.42.0/24")])]
        with patch.object(gateway, "docker", side_effect=responses) as docker:
            self.assertEqual("192.168.42.254", gateway.prepare_network())
        self.assertIn(("network", "create", "--driver", "bridge", "yeshua-net"), [call.args for call in docker.call_args_list])

    def test_daemon_failure_never_attempts_network_creation(self):
        with patch.object(gateway, "docker", side_effect=subprocess.CalledProcessError(1, "docker")) as docker:
            with self.assertRaises(subprocess.CalledProcessError):
                gateway.prepare_network()
        self.assertFalse(any("create" in call.args for call in docker.call_args_list))


@unittest.skipIf(os.name == "nt", "The production environment loader uses Bash/Linux.")
class GatewayEnvironmentTests(unittest.TestCase):
    def prepare(self, profile):
        with tempfile.TemporaryDirectory(prefix="gateway-env-") as directory:
            root = Path(directory)
            script = root / "infra/docker/prepare-gateway-network.py"
            script.parent.mkdir(parents=True)
            script.write_bytes((ROOT / "infra/docker/prepare-gateway-network.py").read_bytes())
            binary = root / "bin"
            binary.mkdir()
            docker = binary / "docker"
            docker.write_text("#!/usr/bin/env python3\nprint(" + repr(json.dumps([network()])) + ")\n")
            docker.chmod(0o755)
            command = shell_function("yeshua_prepare_gateway_environment") + """
yeshua_prepare_gateway_environment || exit 1
python3 - <<'PY'
import json,os
profile=json.loads(os.environ['YESHUA_CENTRAL_AGENT_OAUTH_JSON'])
print(json.dumps({'address':os.environ['YESHUA_GATEWAY_IPV4'],'enabled':profile.get('Enabled'),
 'proxies':profile.get('KnownProxies'),'keyPreserved':profile.get('SigningPrivateKeyPem')=='synthetic-secret-marker'}))
PY
"""
            return subprocess.run(["bash", "-euo", "pipefail", "-c", command], capture_output=True, text=True, timeout=10,
                env={**os.environ, "APP_DIR": str(root), "PATH": str(binary) + os.pathsep + os.environ["PATH"],
                     "YESHUA_CENTRAL_AGENT_OAUTH_JSON": profile})

    def test_enabled_profile_trusts_only_the_reserved_gateway_and_preserves_the_key(self):
        profile = json.dumps({"Enabled": True, "KnownProxies": ["172.18.0.4"], "SigningPrivateKeyPem": "synthetic-secret-marker"})
        result = self.prepare(profile)
        self.assertEqual(0, result.returncode, result.stderr)
        self.assertEqual({"address": "172.18.255.254", "enabled": True, "proxies": ["172.18.255.254"], "keyPreserved": True}, json.loads(result.stdout))
        self.assertNotIn("synthetic-secret-marker", result.stdout + result.stderr)

    def test_disabled_profile_stays_disabled(self):
        result = self.prepare('{"Enabled":false}')
        self.assertEqual(0, result.returncode, result.stderr)
        self.assertFalse(json.loads(result.stdout)["enabled"])

    def test_invalid_profile_fails_without_printing_its_contents(self):
        result = self.prepare("synthetic-secret-marker")
        self.assertNotEqual(0, result.returncode)
        self.assertNotIn("synthetic-secret-marker", result.stdout + result.stderr)


class OAuthGatewayReadinessTests(unittest.TestCase):
    def check(self, metadata=None, error=None, enabled=True):
        source = shell_function("assert_agent_oauth_gateway")
        python = source.split("<<'PY'\n", 1)[1].rsplit("\nPY", 1)[0]
        profile = {"Enabled": enabled, "Issuer": "https://central.example/", "SigningPrivateKeyPem": "synthetic-secret-marker"}
        output = io.StringIO()
        class Response:
            def __enter__(self): return self
            def __exit__(self, *args): pass
            def read(self, size): return json.dumps(metadata).encode()
        with patch.dict(os.environ, YESHUA_CENTRAL_AGENT_OAUTH_JSON=json.dumps(profile)), \
                patch("urllib.request.urlopen", side_effect=error, return_value=Response()) as request, \
                patch("time.sleep"), contextlib.redirect_stdout(output), contextlib.redirect_stderr(output):
            try:
                exec(compile(python, "gateway-readiness", "exec"), {})
                code = 0
            except SystemExit as result:
                code = result.code
        self.assertNotIn("synthetic-secret-marker", output.getvalue())
        return code, request.call_count

    def test_healthy_https_metadata_is_required(self):
        valid = {"issuer": "https://central.example/", "authorization_endpoint": "https://central.example/oauth/authorize",
                 "token_endpoint": "https://central.example/oauth/token", "jwks_uri": "https://central.example/.well-known/jwks",
                 "code_challenge_methods_supported": ["S256"]}
        self.assertEqual((0, 1), self.check(valid))
        for field in ("issuer", "authorization_endpoint", "token_endpoint", "jwks_uri"):
            wrong = copy.deepcopy(valid)
            wrong[field] = "http://unexpected.example/"
            self.assertEqual((1, 8), self.check(wrong))

    def test_https_required_error_fails_deploy_after_bounded_retries(self):
        error = urllib.error.HTTPError("https://central.example/", 400, "HTTPS required", {}, None)
        self.assertEqual((1, 8), self.check(error=error))

    def test_disabled_oauth_requires_no_metadata_request(self):
        self.assertEqual((0, 0), self.check(enabled=False))


if __name__ == "__main__":
    unittest.main()
