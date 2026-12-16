#!/usr/bin/env python3
"""Prepare API sheets and the existing source index from one clean Git snapshot.

Offline only: never deploys, opens SQL or imports the index. Human rendering is
deferred to #122. The existing Engine exporters remain the only producers.
"""
import argparse
import copy
import hashlib
import importlib.util
import json
import os
from pathlib import Path
import subprocess
import tempfile
import xml.etree.ElementTree as ET


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def write_json(path, value):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2, sort_keys=True) + "\n", encoding="utf-8")


def snapshot(root):
    def git(*args):
        return subprocess.check_output(["git", *args], cwd=root, text=True).strip()
    if git("status", "--porcelain", "--untracked-files=normal"):
        raise ValueError("Commit the source changes before preparing a versioned knowledge package.")
    return git("rev-parse", "HEAD")


def source_manifest(root, application, commit):
    path = root / "src/Engine/Yeshua.Engine.AIContextBuilder/Manifests" / (application.lower() + ".example.json")
    if not path.is_file():
        # Reuse actual project references when no reviewed manifest exists.
        # Engine implementation itself is a producer, not part of an app corpus.
        spec = importlib.util.spec_from_file_location("catalog_manifest", root / "scripts/operational/project-business-catalog.py")
        catalog = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(catalog)
        base = root / "src/CQRS/Infrastructure"
        seeds = [catalog.studio_project(root, application),
                 base / ("Yeshua." + application + ".CQRS.Infrastructure.Api") / ("Yeshua." + application + ".CQRS.Infrastructure.Api.csproj")]
        for name in ("Yeshua." + application + ".CQRS.Infrastructure.Worker", "Yeshua.Central.CQRS.Infrastructure.Front"):
            project = base / name / (name + ".csproj")
            if project.is_file(): seeds.append(project)
        pending, found = list(seeds), set()
        while pending:
            project = pending.pop().resolve()
            if project in found or root / "src/Engine" in project.parents: continue
            if root not in project.parents or not project.is_file():
                raise ValueError("Source project is outside the repository or unavailable: " + str(project))
            found.add(project)
            for element in ET.parse(project).iter():
                if element.tag.rsplit("}", 1)[-1] != "ProjectReference": continue
                include = element.get("Include", "")
                if "$" in include or "*" in include:
                    raise ValueError("Use a reviewed source manifest for dynamic project references: " + str(project))
                pending.append(project.parent / include.replace("\\", "/"))
        return {"system": application, "systemType": "Yeshua", "version": "commit-" + commit,
                "commitSha": commit, "solution": str(root / "YeshuaCreator.sln"), "repositories": [],
                "projects": [{"name": p.stem, "projectFile": str(p), "sourceDirectory": str(p.parent)} for p in sorted(found)]}
    source = read_json(path)
    if source["system"] != application:
        raise ValueError("Source manifest application mismatch")
    source.update(version="commit-" + commit, commitSha=commit)
    source["solution"] = str((path.parent / source["solution"]).resolve())
    for project in source["projects"]:
        for key in ("projectFile", "sourceDirectory"):
            project[key] = str((path.parent / project[key]).resolve())
    # Git history import is a separate existing operation, not part of this
    # offline semantic collection. Also works with a .git worktree pointer.
    source["repositories"] = []
    return source


def document_application(document):
    for key, node in document.get("x-yeshua-elements", {}).items():
        return node.get("element", {}).get("application") or key.split("/")[0]
    for methods in document.get("paths", {}).values():
        for operation in methods.values():
            if isinstance(operation, dict):
                identifier = operation.get("operationId", "")
                if identifier and not identifier.startswith("HTTP."):
                    return identifier.split(".")[0]
    return None


def domain_operation(identifier, application):
    if not application or not identifier.startswith(application + "."):
        return False
    local = identifier[len(application) + 1:]
    return not local.startswith(("HTTP.", "Y.", "FileUpload.", "Saga."))


def coverage(document, application=None):
    application = application or document_application(document)
    nodes = document.get("x-yeshua-elements", {})
    counts, gaps, authored, domain_gaps = {}, [], {}, []
    generated_fields = {"Changed", "Deleted", "OperationalEntityId", "TenantID", "UserId", "StandardKey"}
    for key, node in sorted(nodes.items()):
        kind = node["element"]["kind"]
        counts[kind] = counts.get(kind, 0) + 1
        if node.get("documentationSource"):
            authored[kind] = authored.get(kind, 0) + 1
        if not node.get("description") or (kind in ("application", "entity", "operation") and not node.get("behavior")):
            gaps.append(key)
        parts = key.split("/")
        if len(parts) >= 3 and parts[1] == "entity" and not parts[2].startswith("y"):
            if not (kind == "field" and node["element"]["name"] in generated_fields) and not node.get("documentationSource"):
                domain_gaps.append(key)
        if kind == "operation" and domain_operation(node.get("operationId", ""), application) and not node.get("documentationSource"):
            domain_gaps.append(key)
    examined, missing_parameters = business_parameter_coverage(document, application)
    return {"elements": counts, "authoredInDsl": authored, "missingExplanation": gaps,
            "missingDomainAuthoring": domain_gaps,
            "missingClinicalAuthoring": domain_gaps if application == "Clinica" else [],
            "businessParametersExamined": examined,
            "missingBusinessParameters": missing_parameters,
            "complete": not gaps and not domain_gaps and not missing_parameters}


def business_parameter_coverage(document, application=None):
    """Inspect actual HTTP types as well as DSL nodes, including custom partial fields."""
    application = application or document_application(document)
    definitions = document.get("components", {}).get("schemas", {})
    missing, examined = [], 0

    def merge(left, right):
        value = copy.deepcopy(left)
        for key, item in right.items():
            value[key] = merge(value[key], item) if isinstance(item, dict) and isinstance(value.get(key), dict) else copy.deepcopy(item)
        return value

    def walk(schema, path, direction, seen=()):
        nonlocal examined
        if not isinstance(schema, dict): return
        reference = schema.get("$ref")
        if reference:
            if reference in seen: return
            seen += (reference,)
            schema = merge(definitions[reference.split("/")[-1]], {key: item for key, item in schema.items() if key != "$ref"})
        for name, item in schema.get("properties", {}).items():
            if (direction == "input" and item.get("readOnly")) or (direction == "output" and item.get("writeOnly")):
                continue
            examined += 1
            if not item.get("x-yeshua-documentation", {}).get("description"):
                missing.append(path + "." + name)
            walk(item, path + "." + name, direction, seen)
        if "items" in schema: walk(schema["items"], path + "[]", direction, seen)
        for kind in ("anyOf", "allOf", "oneOf"):
            for item in schema.get(kind, []): walk(item, path, direction, seen)

    for methods in document.get("paths", {}).values():
        for operation in methods.values():
            if not isinstance(operation, dict) or not domain_operation(operation.get("operationId", ""), application): continue
            for direction, sources in (("input", [operation.get("requestBody", {})]), ("output", operation.get("responses", {}).values())):
                for source in sources:
                    for media in source.get("content", {}).values():
                        walk(media.get("schema", {}), operation["operationId"] + "/" + direction, direction)
    return examined, sorted(set(missing))


def prepare(root, output, applications, no_restore=False):
    commit = snapshot(root)
    if output == root or root in output.parents:
        raise ValueError("Knowledge output must stay outside the source checkout.")
    if output.exists():
        raise ValueError("Choose a new output directory; existing packages are never overwritten.")
    spec = importlib.util.spec_from_file_location("business_catalog", root / "scripts/operational/project-business-catalog.py")
    catalog = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(catalog)
    known = {app["application"] for app in catalog.application_catalog(root)}
    if not applications or not set(applications) <= known or len(set(applications)) != len(applications):
        raise ValueError("Select distinct applications from the published application catalog.")
    # Validate all inputs before doing a build.
    manifests = {app: source_manifest(root, app, commit) for app in applications}
    output.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(prefix="yeshua-knowledge-", dir=output.parent) as temporary:
        stage = Path(temporary) / "package"
        stage.mkdir()
        producer = root / "src/Engine/Yeshua.Engine.AIContextBuilder/Yeshua.Engine.AIContextBuilder.csproj"
        producer_output = Path(temporary) / "source-producer"
        build = ["dotnet", "build", str(producer), "-c", "Release", "-m:1", "--disable-build-servers",
                 "--output", str(producer_output),
                 "-p:BuildInParallel=false", "-p:UseSharedCompilation=false", "-p:WarningLevel=0"]
        if no_restore:
            build.append("--no-restore")
        subprocess.run(build, cwd=root, check=True, timeout=900)
        summaries = []
        for app in sorted(applications):
            app_dir = stage / app
            catalog.build_all(root, app_dir / "catalog", "https://playsis.com.br", commit=commit,
                              no_restore=no_restore, application=app)
            manifest_path = app_dir / "source-manifest.json"
            write_json(manifest_path, manifests[app])
            subprocess.run(["dotnet", str(producer_output / (producer.stem + ".dll")),
                            "--export-source-index", "--manifest", str(manifest_path), "--output", str(app_dir / "sources")],
                           cwd=root, check=True, timeout=3600)
            document = read_json(app_dir / "catalog" / (app + ".openapi.json"))
            if document.get("x-yeshua-source", {}).get("commitSha") != commit:
                raise ValueError("Catalog/source snapshot mismatch: " + app)
            report = coverage(document, app)
            write_json(app_dir / "coverage.json", report)
            if app in {"Clinica", "Memorias"} and not report["complete"]:
                raise ValueError(app + " documentation has uncovered elements: " + ", ".join((report["missingExplanation"] + report["missingDomainAuthoring"] + report["missingBusinessParameters"])[:20]))
            summaries.append({"application": app, "commitSha": commit, "coverage": report})
        if snapshot(root) != commit:
            raise ValueError("The source snapshot changed during preparation.")
        hashes = {p.relative_to(stage).as_posix(): hashlib.sha256(p.read_bytes()).hexdigest()
                  for p in sorted(stage.rglob("*")) if p.is_file()}
        write_json(stage / "knowledge.json", {"schemaVersion": 1, "commitSha": commit,
                   "applications": summaries, "files": hashes, "databaseImported": False})
        stage.rename(output)
    print("Knowledge prepared: " + str(output) + ". No SQL import or deployment performed.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--repository-root", type=Path, default=Path(__file__).resolve().parents[2])
    parser.add_argument("--application", action="append", required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--no-restore", action="store_true")
    args = parser.parse_args()
    prepare(args.repository_root.resolve(), args.output.resolve(), args.application, args.no_restore)
