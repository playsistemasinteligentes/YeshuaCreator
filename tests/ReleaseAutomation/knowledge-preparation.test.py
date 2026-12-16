import importlib.util
import json
from pathlib import Path
import unittest
from unittest.mock import patch

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location("knowledge", ROOT / "scripts/operational/prepare-knowledge.py")
knowledge = importlib.util.module_from_spec(spec)
spec.loader.exec_module(knowledge)


class KnowledgePreparationTests(unittest.TestCase):
    def test_dirty_sources_are_rejected_before_any_build_or_import(self):
        with patch.object(knowledge.subprocess, "check_output", return_value=" M changed.cs\n"), \
             patch.object(knowledge.subprocess, "run") as run:
            with self.assertRaisesRegex(ValueError, "Commit the source"):
                knowledge.prepare(ROOT, ROOT.parent / "unused-knowledge", ["Clinica"])
            run.assert_not_called()

    def test_the_existing_source_manifest_is_rebound_to_the_same_snapshot(self):
        commit = "a" * 40
        document = knowledge.source_manifest(ROOT, "Clinica", commit)
        self.assertEqual(document["commitSha"], commit)
        self.assertEqual(document["version"], "commit-" + commit)
        self.assertEqual(document["repositories"], [])
        self.assertTrue(Path(document["solution"]).is_file())
        for project in document["projects"]:
            self.assertTrue(Path(project["projectFile"]).is_file())
            self.assertTrue(Path(project["sourceDirectory"]).is_dir())

    def test_coverage_does_not_treat_generated_business_text_as_authored_documentation(self):
        nodes = {"Clinica/entity/Paciente": {"element": {"kind": "entity", "name": "Paciente"},
                 "description": "Paciente", "behavior": "Generated"}}
        report = knowledge.coverage({"x-yeshua-elements": nodes})
        self.assertFalse(report["complete"])
        self.assertEqual(report["missingClinicalAuthoring"], ["Clinica/entity/Paciente"])
        nodes["Clinica/entity/Paciente"]["documentationSource"] = {"symbolKey": "named-helper"}
        self.assertTrue(knowledge.coverage({"x-yeshua-elements": nodes})["complete"])

    def test_the_packaged_clinica_has_no_missing_public_documentation(self):
        catalog = ROOT / "src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Shared/Custon/BusinessMcp/Catalog/Clinica.openapi.json"
        report = knowledge.coverage(knowledge.read_json(catalog))
        self.assertTrue(report["complete"], json.dumps(report, ensure_ascii=False))
        self.assertEqual(294, report["elements"]["operation"])
        self.assertEqual(13, report["authoredInDsl"]["entity"])
        self.assertGreaterEqual(report["authoredInDsl"]["parameter"], 300)

    def test_custom_api_fields_cannot_hide_behind_complete_dsl_nodes(self):
        document = {"paths": {"/read": {"post": {"operationId": "Clinica.Clinica.Actions.Read",
                    "responses": {"200": {"content": {"application/json": {"schema": {
                        "$ref": "#/components/schemas/Result", "properties": {
                            "known": {"x-yeshua-documentation": {"description": "Known"}}}}}}}}}}},
                    "components": {"schemas": {"Result": {"type": "object", "properties": {
                        "known": {"type": "string"}, "customPartial": {"type": "integer"}}}}}}
        count, gaps = knowledge.business_parameter_coverage(document)
        self.assertEqual(2, count)
        self.assertEqual(["Clinica.Clinica.Actions.Read/output.customPartial"], gaps)

    def test_memorias_requires_authored_business_rules_and_real_parameter_explanations(self):
        identifier = "Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum"
        node = {"element": {"kind": "operation", "name": "SolicitarPublicacaoAlbum", "application": "Memorias"},
                "operationId": identifier, "description": "Generated description", "behavior": "Generated rule"}
        album_id = {"type": "integer"}
        document = {"x-yeshua-elements": {"Memorias/operation/" + identifier: node},
                    "paths": {"/publish": {"post": {"operationId": identifier, "requestBody": {
                        "content": {"application/json": {"schema": {"type": "object", "properties": {"albumId": album_id}}}}}}}}}
        report = knowledge.coverage(document)
        self.assertFalse(report["complete"])
        self.assertEqual(["Memorias/operation/" + identifier], report["missingDomainAuthoring"])
        node["documentationSource"] = {"symbolKey": "named-documentary-method"}
        self.assertEqual([identifier + "/input.albumId"], knowledge.coverage(document)["missingBusinessParameters"])
        album_id["x-yeshua-documentation"] = {"description": "Album escolhido a partir do cadastro."}
        self.assertTrue(knowledge.coverage(document)["complete"])

    def test_domain_coverage_keeps_shared_transport_separate_and_accepts_compound_app_names(self):
        self.assertTrue(knowledge.domain_operation("APS.ADM.Cadastros.Alterar", "APS.ADM"))
        self.assertTrue(knowledge.domain_operation("Memorias.Memorias.YouTube.ListarConexoesYouTube", "Memorias"))
        for identifier in ["Memorias.FileUpload.Infra.SendFile", "Memorias.Y.Contas.Login",
                           "Memorias.Saga.Operacao.RetrySagaStep", "Memorias.HTTP.POST./yapi/Album/PostAlbum",
                           "Clinica.Clinica.Atendimentos.ConsultarAtendimentos"]:
            self.assertFalse(knowledge.domain_operation(identifier, "Memorias"), identifier)

    def test_readonly_inputs_and_writeonly_outputs_are_not_fillable_or_returned_fields(self):
        identifier = "Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum"
        properties = {"derived": {"type": "string", "readOnly": True},
                      "secret": {"type": "string", "writeOnly": True}}
        document = {"paths": {"/publish": {"post": {"operationId": identifier,
                    "requestBody": {"content": {"application/json": {"schema": {"properties": properties}}}},
                    "responses": {"200": {"content": {"application/json": {"schema": {"properties": properties}}}}}}}}}
        count, missing = knowledge.business_parameter_coverage(document)
        self.assertEqual(2, count)
        self.assertEqual([identifier + "/input.secret", identifier + "/output.derived"], missing)


if __name__ == "__main__":
    unittest.main()
