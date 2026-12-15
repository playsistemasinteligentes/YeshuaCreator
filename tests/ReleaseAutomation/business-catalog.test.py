import copy
import importlib.util
import json
from pathlib import Path
import tempfile
import unittest
import os
import shlex
import socket
import subprocess
from unittest.mock import patch

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location("business_catalog", ROOT / "scripts/operational/project-business-catalog.py")
catalog = importlib.util.module_from_spec(spec)
spec.loader.exec_module(catalog)


def contracts(application="Sample"):
    identity = application + ".Commands.Actions.Read"
    route = "/yapi/Commands/ActionsReadUseCase"
    description = "Reads the authenticated user's records."
    declaration = {"application": application, "operations": [{"operationId": identity, "path": route,
        "description": description, "grant": "sample.read", "scope": "application:" + application,
        "publicMetadata": True}]}
    operation = {"operationId": identity, "description": description, "security": [{"Bearer": []}],
        "requestBody": {"content": {"application/json": {"schema": {"$ref": "#/components/schemas/Input"}}}},
        "responses": {"200": {"content": {"application/json": {"schema": {"$ref": "#/components/schemas/Output"}}}}}}
    document = {"openapi": "3.0.1", "info": {"title": application, "version": "v1"},
        "paths": {route: {"post": operation}, "/yapi/internal": {"post": {"operationId": "Hidden"}}},
        "components": {"securitySchemes": {"Bearer": {"type": "http", "scheme": "bearer"}}, "schemas": {
            "Input": {"type": "object"}, "Output": {"type": "object", "properties": {
                "next": {"$ref": "#/components/schemas/Output"}}}, "Hidden": {"type": "object"}}}}
    return declaration, document


class CatalogTests(unittest.TestCase):
    def test_catalog_image_includes_the_offline_contract_compile_target(self):
        dockerfile = (ROOT / "infra/Shared/DockerCompose/business-catalog/Dockerfile").read_text()
        self.assertIn("COPY Directory.Build.props Directory.Build.targets ./", dockerfile)
        self.assertLess(dockerfile.index("COPY Directory.Build.props Directory.Build.targets ./"),
                        dockerfile.index("--build-all --no-restore"))
        targets = (ROOT / "Directory.Build.targets").read_text()
        self.assertIn("YeshuaApiContractDirectory", targets)
        self.assertIn("BusinessApiContract.Metadata.cs", targets)

    def test_native_documentation_and_option_labels_survive_the_existing_projection(self):
        declaration, document = contracts()
        operation = next(iter(document["paths"].values()))["post"]
        operation["x-yeshua-documentation"] = {"objective": "Review before confirming", "terms": ["repetir consultas"]}
        document["components"]["schemas"]["Input"]["properties"] = {"intervaloDias": {
            "type": "integer", "enum": [7, 14], "description": "Days between visits",
            "x-yeshua-options": [{"id": 7, "description": "Semanal"}, {"id": 14, "description": "Quinzenal"}]}}
        projected, _ = catalog.from_dsl(document, declaration)
        self.assertEqual(operation["x-yeshua-documentation"], next(iter(projected["paths"].values()))["post"]["x-yeshua-documentation"])
        self.assertEqual(document["components"]["schemas"]["Input"], projected["components"]["schemas"]["Input"])

    def test_correlation_identity_and_snapshot_survive_projection_without_being_rewritten(self):
        declaration, document = contracts()
        document["x-yeshua-source"] = {"commitSha": "a" * 40}
        document["x-yeshua-elements"] = {"Sample/entity/Record": {"element": {
            "id": "Sample/entity/Record", "application": "Sample", "kind": "entity", "name": "Record"}}}
        projected, _ = catalog.from_dsl(document, declaration)
        self.assertEqual(document["x-yeshua-source"], projected["x-yeshua-source"])
        self.assertEqual(document["x-yeshua-elements"], projected["x-yeshua-elements"])

    def test_all_native_api_operations_are_discovered_without_an_opt_in(self):
        declaration, document = contracts()
        projected, exposures = catalog.from_dsl(document, declaration)
        self.assertEqual(2, len(projected["paths"]))
        self.assertIn("/yapi/internal", projected["paths"])
        self.assertEqual({"Input", "Output"}, set(projected["components"]["schemas"]))
        self.assertEqual(document["components"]["schemas"]["Output"], projected["components"]["schemas"]["Output"])
        self.assertEqual(2, len(exposures))
        self.assertTrue(all(e["publicMetadata"] for e in exposures))

    def test_only_an_explicit_marker_excludes_an_operation(self):
        declaration, document = contracts()
        document["paths"]["/yapi/internal"]["post"]["x-yeshua-agent-excluded"] = True
        projected, exposures = catalog.from_dsl(document, declaration)
        self.assertEqual(1, len(exposures))
        self.assertNotIn("/yapi/internal", projected["paths"])

    def test_crud_query_anonymous_and_multipart_contracts_are_not_silently_filtered(self):
        declaration, document = contracts()
        for method in ("get", "put", "delete", "patch"):
            document["paths"]["/yapi/records/{id}/" + method] = {method: {
                "parameters": [{"in": "path", "name": "id", "required": True, "schema": {"type": "integer"}}],
                "security": [], "responses": {"204": {"description": "OK"}}}}
        document["paths"]["/yapi/upload"] = {"post": {"requestBody": {"content": {"multipart/form-data": {
            "schema": {"type": "object", "properties": {"file": {"type": "string", "format": "binary"}}}}}},
            "responses": {"201": {"description": "Created"}}}}
        projected, exposures = catalog.from_dsl(document, declaration)
        self.assertEqual(7, len(exposures))
        self.assertIn("multipart/form-data", projected["paths"]["/yapi/upload"]["post"]["requestBody"]["content"])

    def test_stale_dsl_metadata_and_exclusions_stop_the_build(self):
        for defect in ("identity", "description", "exclusion"):
            with self.subTest(defect=defect):
                declaration, document = contracts()
                operation = next(iter(document["paths"].values()))["post"]
                if defect == "identity": operation["operationId"] = "Stale"
                if defect == "description": operation["description"] = "Stale"
                if defect == "exclusion": operation["x-yeshua-agent-excluded"] = True
                with self.assertRaises(ValueError):
                    catalog.from_dsl(document, declaration)

    def test_new_app_is_discovered_from_existing_front_catalog_without_mcp_edits(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            front = root / "src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Front/wwwroot"
            front.mkdir(parents=True)
            (front / "applications.json").write_text(json.dumps([
                {"application": app, "apiBasePath": "/apps/" + app.lower() + "/yapi"}
                for app in ("Central", "NewApp")]))
            for app in ("Central", "NewApp"):
                studio = root / "src/Studio" / ("Yeshua.Studio." + app)
                studio.mkdir(parents=True)
                (studio / (studio.name + ".csproj")).write_text("<Project />")
            calls = []

            def compiler(arguments, **kwargs):
                calls.append(arguments)
                if "--export-business-catalog" in arguments:
                    app = Path(arguments[1]).stem.removeprefix("Yeshua.Studio.")
                    target = Path(arguments[-1]); target.parent.mkdir(parents=True, exist_ok=True)
                    target.write_text(json.dumps(contracts(app)[0]))
                elif "--export-api-contract" in arguments:
                    app = Path(arguments[1]).name.removeprefix("Yeshua.").removesuffix(".CQRS.Infrastructure.Api.dll")
                    Path(arguments[-1]).write_text(json.dumps(contracts(app)[1]))

            output = root / "catalog"
            with patch.object(catalog.subprocess, "run", side_effect=compiler):
                catalog.build_all(root, output, "https://example.test")
            manifest = json.loads((output / "manifest.json").read_text())
            self.assertEqual(["Central", "NewApp"], [item["application"] for item in manifest["sources"]])
            self.assertEqual("https://example.test/apps/newapp/", manifest["sources"][1]["baseAddress"])
            self.assertEqual("--validate-business-catalog", calls[-1][-2])
            self.assertTrue(all("--database-only" not in call for call in calls))
            self.assertFalse(any("--export-openapi" in call for call in calls))
            self.assertEqual("Yeshua.Engine native API contracts", manifest["generatedBy"])
            api_builds = [call for call in calls if len(call) > 2 and call[1] == "build" and "Infrastructure.Api.csproj" in call[2]]
            outputs = [call[call.index("--output") + 1] for call in api_builds]
            self.assertEqual(2, len(set(outputs)))

    def test_gateway_origin_is_not_taken_from_untrusted_or_noncanonical_addresses(self):
        for origin in ("http://example.test", "https://example.test/path", "https://user:pass@example.test", "https://example.test?key=x"):
            with self.assertRaises(ValueError):
                catalog.build_all(ROOT, ROOT / ".artifacts/unused", origin)


@unittest.skipIf(os.name == "nt", "Production deployment uses Bash/Linux.")
class CatalogDeploymentTests(unittest.TestCase):
    def test_https_is_restored_before_a_catalog_build_failure(self):
        source = (ROOT / "infra/docker/deploy.sh").read_text()
        preparation = source[source.index("prepare_deploy() {"):source.index("assert_https_config() {")]
        for valid_certificate in (True, False):
            with self.subTest(valid_certificate=valid_certificate), tempfile.TemporaryDirectory(prefix="bc-https-") as temporary:
                root = Path(temporary)
                configuration = root / "nginx/conf.d"
                configuration.mkdir(parents=True)
                template = configuration / "20-https.conf.disabled"
                template.write_text("existing HTTPS configuration\n")
                active = configuration / "20-https.conf"
                if not valid_certificate:
                    active.write_text("previous configuration\n")
                certificate, key = root / "certificate.pem", root / "key.pem"
                certificate.touch()
                key.touch()
                with socket.socket(socket.AF_UNIX) as sock:
                    path = root / "docker.sock"
                    sock.bind(str(path))
                    script = "APP_DIR=" + shlex.quote(str(root)) + "\nSHARED_DIR=" + shlex.quote(str(root)) + "\n"
                    script += "YESHUA_COMMIT_SHA=synthetic\n"
                    script += "deploy_step() { shift 2; \"$@\"; }\npython3() { :; }\n"
                    script += "yeshua_prepare_business_catalog() { return 42; }\n"
                    script += "openssl() { return " + ("0" if valid_certificate else "1") + "; }\n"
                    script += preparation.replace("/var/run/docker.sock", str(path)).replace(
                        "/etc/letsencrypt/live/playsis.com.br/fullchain.pem", str(certificate)).replace(
                        "/etc/letsencrypt/live/playsis.com.br/privkey.pem", str(key))
                    result = subprocess.run(["bash", "-euo", "pipefail", "-c", script],
                        capture_output=True, text=True, timeout=10)
                self.assertEqual(42, result.returncode, result.stderr)
                self.assertEqual(valid_certificate, active.exists())
                if valid_certificate:
                    self.assertEqual(template.read_bytes(), active.read_bytes())

    @staticmethod
    def function(name):
        for filename in ("deploy.sh", "load-deploy-env.sh"):
            source = (ROOT / "infra/docker" / filename).read_text()
            if name + "() {" in source:
                start = source.index(name + "() {")
                return source[start:source.index("\n}\n", start) + 3]
        raise ValueError("Missing deploy function: " + name)

    def test_contract_build_precedes_service_changes_and_failure_stops_preparation(self):
        for fail in (False, True):
            with self.subTest(fail=fail), tempfile.TemporaryDirectory(prefix="bc-") as temporary:
                root = Path(temporary)
                variables = {"APP_DIR": root, **{key: root / key for key in (
                    "SHARED_DIR", "CENTRAL_DIR", "CLINICA_DIR", "APS_ADM_DIR", "FISCAL_DIR", "MEMORIAS_DIR", "PRESENCA_DIR")}}
                for key, value in variables.items():
                    value.mkdir(exist_ok=True)
                    (value / "fixture.sh").write_text("true\n")
                with socket.socket(socket.AF_UNIX) as sock:
                    path = root / "docker.sock"; sock.bind(str(path))
                    script = "\n".join(key + "=" + shlex.quote(str(value)) for key, value in variables.items()) + "\n"
                    script += """
deploy_emit() { printf '%s\n' "$*" >> "$APP_DIR/events"; }
python3() { :; }
git() { printf 'aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa'; }
docker() { printf '%s\n' "$*" >> "$APP_DIR/calls"; return "${FAIL_BUILD:-0}"; }
"""
                    script += self.function("deploy_step")
                    script += self.function("yeshua_prepare_business_catalog")
                    script += self.function("prepare_deploy").replace("/var/run/docker.sock", str(path))
                    script += '\ndeploy_step host preparation prepare_deploy\nprintf "shared=%s\\n" "$YESHUA_BUILD_SHARED"\n'
                    result = subprocess.run(["bash", "-euo", "pipefail", "-c", script],
                        env={**os.environ, "BASH_ENV": "/dev/null", "FAIL_BUILD": "42" if fail else "0"}, capture_output=True, text=True, timeout=10)
                self.assertEqual(42 if fail else 0, result.returncode, result.stderr)
                calls = (root / "calls").read_text()
                self.assertIn("business-catalog/Dockerfile", calls)
                self.assertIn("yeshua-business-catalog:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", calls)
                self.assertNotIn("compose up", calls)
                self.assertEqual(not fail, "shared=1" in result.stdout)
                events = (root / "events").read_text()
                self.assertEqual(not fail, "step_completed host business-catalog" in events)

    def test_child_scripts_reuse_the_same_catalog_without_rebuilding_it(self):
        with tempfile.TemporaryDirectory(prefix="bc-") as temporary:
            root = Path(temporary)
            script = "APP_DIR=" + shlex.quote(str(root)) + "\n"
            script += """
deploy_emit() { :; }
git() { printf 'aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa'; }
docker() { printf '%s\n' "$*" >> "$APP_DIR/calls"; }
"""
            script += self.function("deploy_step")
            script += self.function("yeshua_prepare_business_catalog")
            script += '\nyeshua_prepare_business_catalog\nyeshua_prepare_business_catalog\n'
            result = subprocess.run(["bash", "-euo", "pipefail", "-c", script],
                env={**os.environ, "BASH_ENV": "/dev/null"}, capture_output=True, text=True, timeout=10)
            self.assertEqual(0, result.returncode, result.stderr)
            calls = (root / "calls").read_text().splitlines()
            self.assertEqual(1, len(calls))
            self.assertNotIn("migration", calls[0])


if __name__ == "__main__":
    unittest.main()
