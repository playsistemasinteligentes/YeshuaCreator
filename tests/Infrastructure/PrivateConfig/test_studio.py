import contextlib
import io
import json
import os
from pathlib import Path
import subprocess
import sys
import unittest
from unittest.mock import patch

from test_credentials import ROOT, configured, credentials


VARIABLE = "YESHUA_AGENT_STUDIO_CONNECTIONS_JSON"


class StudioTests(unittest.TestCase):
    def profile(self):
        return json.dumps({
            "CentralAuthorizationConectionString": "fixture-central-authorization",
            "Applications": {
                app: {"ReadConectionString": "fixture-read-" + app,
                      "WriteConectionString": "fixture-write-" + app}
                for app in credentials.DB_KEYS
            },
        })

    def launch(self, target="central", mode="database", profile=None, returncode=0):
        values = {VARIABLE: profile if profile is not None else self.profile(),
                  "MYCONFIG__READCONECTIONSTRING": "wrong-inherited-read",
                  "MYCONFIG__WRITECONECTIONSTRING": "wrong-inherited-write",
                  "MYCONFIG__CENTRALAUTHORIZATIONCONECTIONSTRING": "wrong-inherited-authorization",
                  "MYCONFIG__SOURCE": "wrong-inherited-workspace"}
        with patch.dict(os.environ, values), patch.object(credentials.subprocess, "run") as run, \
                patch.object(credentials, "read_json") as read, contextlib.redirect_stdout(io.StringIO()) as output:
            run.return_value.returncode = returncode
            code = credentials.run_studio(target, mode)
            self.assertEqual(values[VARIABLE], os.environ[VARIABLE])
            read.assert_not_called()
        self.assertNotIn("fixture-", output.getvalue())
        return code, run.call_args

    def test_each_app_receives_only_its_sql_connections_and_the_current_workspace(self):
        for target, app in credentials.APPS.items():
            with self.subTest(app=app):
                _, call = self.launch(target)
                args = call.args[0]
                env = call.kwargs["env"]
                self.assertEqual("fixture-read-" + app, env["MYCONFIG__READCONECTIONSTRING"])
                self.assertEqual("fixture-write-" + app, env["MYCONFIG__WRITECONECTIONSTRING"])
                self.assertEqual("fixture-central-authorization", env["MYCONFIG__CENTRALAUTHORIZATIONCONECTIONSTRING"])
                self.assertEqual(str(ROOT), env["MYCONFIG__SOURCE"])
                self.assertNotIn(VARIABLE, env)
                self.assertNotIn("fixture-", " ".join(args))
                self.assertEqual("--database-only", args[-1])
                self.assertTrue(Path(args[3]).is_file())

    def test_codegen_needs_no_sql_profile_or_readable_private_file(self):
        _, call = self.launch(mode="codegen", profile="not-even-json")
        self.assertEqual("--codegen-only", call.args[0][-1])
        for key in ("READ", "WRITE", "CENTRALAUTHORIZATION"):
            self.assertEqual("", call.kwargs["env"]["MYCONFIG__" + key + "CONECTIONSTRING"])

    def test_installed_launcher_targets_the_older_task_checkout_without_requiring_its_loader(self):
        workspace = Path("/workspace/tasks/older-task").resolve()
        with patch.object(Path, "cwd", return_value=workspace), patch.object(Path, "is_file", return_value=True), \
                patch.dict(os.environ, {VARIABLE: self.profile()}), patch.object(credentials.subprocess, "run") as run, \
                contextlib.redirect_stdout(io.StringIO()):
            run.return_value.returncode = 0
            self.assertEqual(0, credentials.run_studio("central", "database"))
        self.assertEqual(workspace, run.call_args.kwargs["cwd"])
        self.assertEqual(str(workspace), run.call_args.kwargs["env"]["MYCONFIG__SOURCE"])
        self.assertTrue(str(run.call_args.args[0][3]).startswith(str(workspace)))

    def test_database_does_not_fall_back_to_inherited_or_another_apps_connections(self):
        profiles = ["", "fixture-malformed-secret", "null", "[]", "{}"]
        document = json.loads(self.profile())
        del document["Applications"]["Central"]
        profiles.append(json.dumps(document))
        for name in ("ReadConectionString", "WriteConectionString", "CentralAuthorizationConectionString"):
            document = json.loads(self.profile())
            container = document if name.startswith("Central") else document["Applications"]["Central"]
            container[name] = ""
            profiles.append(json.dumps(document))
        for profile in profiles:
            with self.subTest(profile_kind=type(profile).__name__), patch.dict(os.environ, {VARIABLE: profile}), \
                    patch.object(credentials.subprocess, "run") as run:
                with self.assertRaises(credentials.ConfigurationError) as error:
                    credentials.run_studio("central", "database")
                run.assert_not_called()
                self.assertNotIn("fixture-", str(error.exception))

    def test_invalid_target_or_mode_never_starts_a_child(self):
        for target, mode in (("all", "database"), ("shared", "codegen"), ("../central", "database"), ("central", "generate")):
            with patch.object(credentials.subprocess, "run") as run:
                with self.assertRaises(credentials.ConfigurationError):
                    credentials.run_studio(target, mode)
                run.assert_not_called()

    def test_child_exit_code_is_preserved(self):
        code, _ = self.launch(returncode=17)
        self.assertEqual(17, code)

    def test_cli_defaults_to_codegen_before_any_private_file_read(self):
        with patch.object(sys, "argv", ["credentials.py", "studio", "--target", "central"]), \
                patch.object(credentials, "run_studio", return_value=0) as run, \
                patch.object(credentials, "read_json") as read:
            self.assertEqual(0, credentials.main())
            run.assert_called_once_with("central", "codegen")
            read.assert_not_called()

    def test_cli_rejects_mixed_private_export_and_studio_modes(self):
        for extra in (["--include-shared"], ["--test-profile", "Smoke"], ["--from-running-containers"],
                      ["--file=/protected/credentials.json"]):
            with patch.object(sys, "argv", ["credentials.py", "studio", "--target", "central", *extra]), \
                    patch.object(credentials, "run_studio") as run, contextlib.redirect_stderr(io.StringIO()):
                self.assertEqual(1, credentials.main())
                run.assert_not_called()

    def test_child_really_receives_selected_environment_without_parent_mutation(self):
        real_run = subprocess.run
        def child(command, **options):
            code = ("import os; assert os.environ['MYCONFIG__READCONECTIONSTRING']=='fixture-read-Clinica'; "
                    "assert os.environ['MYCONFIG__CENTRALAUTHORIZATIONCONECTIONSTRING']=='fixture-central-authorization'; "
                    "assert 'YESHUA_AGENT_STUDIO_CONNECTIONS_JSON' not in os.environ")
            return real_run([sys.executable, "-c", code], **options)
        with patch.dict(os.environ, {VARIABLE: self.profile()}), \
                patch.object(credentials.subprocess, "run", side_effect=child), \
                contextlib.redirect_stdout(io.StringIO()):
            self.assertEqual(0, credentials.run_studio("clinica", "database"))
            self.assertEqual(self.profile(), os.environ[VARIABLE])

    def test_projection_uses_existing_credentials_only_when_development_is_enabled(self):
        for enabled in (True, False):
            with patch.object(Path, "exists", lambda p: p.name == "providers.json"), \
                    patch.object(credentials, "read_json", return_value={"AgentDevelopment": {"Enabled": enabled}}), \
                    patch.object(credentials, "LEGACY_MEMORIAS_ROOT", ROOT / ".absent-test-vault"), \
                    patch.dict(os.environ, {VARIABLE: "untrusted-inherited-secret"}):
                document = configured()
                result = credentials.environment(document, Path("/private"), "shared")
                if enabled:
                    profile = json.loads(result[VARIABLE])
                    self.assertEqual(document["Shared"]["CentralAuthorization"]["ConnectionString"],
                                     profile["CentralAuthorizationConectionString"])
                    self.assertEqual(document["Apps"]["Central"]["MyConfig"], profile["Applications"]["Central"])
                    self.assertEqual({"Applications", "CentralAuthorizationConectionString"}, set(profile))
                    for app in profile["Applications"].values():
                        self.assertEqual({"ReadConectionString", "WriteConectionString"}, set(app))
                else:
                    self.assertEqual("", result[VARIABLE])
                other = credentials.environment(document, Path("/private"), "central")
                self.assertEqual("", other[VARIABLE])


if __name__ == "__main__":
    unittest.main()
