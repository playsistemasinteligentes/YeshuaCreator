#!/usr/bin/env python3
"""Build the business catalog from native Engine/API contracts.

No running API, SQL, credentials or schema inference. The Engine supplies the
typed contracts and explicit exclusions; all published HTTP operations are included.
OpenAPI is only the static interchange format, not a Swagger dependency.
"""
import argparse
import copy
import json
import os
import re
import subprocess
import tempfile
from pathlib import Path
from urllib.parse import urlsplit


def project(document, operation_ids):
    result = {"openapi": document["openapi"], "info": document["info"], "paths": {}}
    for extension in ("x-yeshua-source", "x-yeshua-elements"):
        if extension in document:
            result[extension] = copy.deepcopy(document[extension])
    found = set()
    for path, methods in document["paths"].items():
        for method, operation in methods.items():
            if not isinstance(operation, dict) or operation.get("operationId") not in operation_ids:
                continue
            identity = operation["operationId"]
            if identity in found:
                raise ValueError("Ambiguous operation: " + identity)
            found.add(identity)
            result["paths"].setdefault(path, {})[method] = copy.deepcopy(operation)
            if "parameters" in methods:
                result["paths"][path]["parameters"] = copy.deepcopy(methods["parameters"])
    if found != operation_ids:
        raise ValueError("Missing operations: " + ", ".join(sorted(operation_ids - found)))
    pending = []

    def refs(value):
        if isinstance(value, dict):
            if "$ref" in value:
                pending.append(value["$ref"])
            for child in value.values():
                refs(child)
        elif isinstance(value, list):
            for child in value:
                refs(child)

    refs(result)
    result["components"] = {"schemas": {}, "securitySchemes": copy.deepcopy(document.get("components", {}).get("securitySchemes", {}))}
    while pending:
        reference = pending.pop()
        prefix = "#/components/schemas/"
        if not reference.startswith(prefix):
            raise ValueError("Unsupported reference: " + reference)
        key = reference[len(prefix):].replace("~1", "/").replace("~0", "~")
        if key in result["components"]["schemas"]:
            continue
        schema = copy.deepcopy(document["components"]["schemas"][key])
        result["components"]["schemas"][key] = schema
        refs(schema)
    return result


def from_dsl(document, declaration):
    """Export actual API operations; the DSL can only explicitly exclude them."""
    document = copy.deepcopy(document)
    declared = {}
    for item in declaration["operations"]:
        identity, route = item["operationId"], item["path"]
        if identity in declared or not identity.startswith(declaration["application"] + "."):
            raise ValueError("Invalid or duplicate DSL operation: " + identity)
        actual = document.get("paths", {}).get(route, {}).get("post", {})
        if actual.get("operationId") != identity or actual.get("description") != item["description"]:
            raise ValueError("API/DSL mismatch; regenerate the application: " + identity)
        if bool(actual.get("x-yeshua-agent-excluded")) != bool(item.get("excludedFromAgents")):
            raise ValueError("API/DSL exclusion mismatch: " + identity)
        declared[identity] = item
    identities, exposures = set(), []
    for route, methods in document.get("paths", {}).items():
        for method, actual in methods.items():
            if method.lower() not in {"get", "post", "put", "delete", "patch", "head", "options", "trace"}:
                continue
            if actual.get("x-yeshua-agent-excluded") is True:
                continue
            identity = actual.setdefault("operationId", declaration["application"] + ".HTTP." + method.upper() + "." + route)
            if identity in identities:
                raise ValueError("Ambiguous operation: " + identity)
            actual["description"] = actual.get("description") or actual.get("summary") or method.upper() + " " + route
            item = declared.get(identity, {})
            identities.add(identity)
            exposures.append({"operationId": identity, "grant": item.get("grant", "application:" + declaration["application"]),
                "scope": "application:" + declaration["application"], "publicMetadata": True})
    return project(document, identities), sorted(exposures, key=lambda item: item["operationId"])


def studio_project(root, application):
    conventional = root / "src/Studio" / ("Yeshua.Studio." + application)
    if conventional.is_dir():
        return conventional / (conventional.name + ".csproj")
    matches = []
    for settings in (root / "src/Studio").glob("*/appsettings.json"):
        document = json.loads(settings.read_text(encoding="utf-8-sig"))
        config = next((value for key, value in document.items() if key.lower() == "myconfig"), {})
        name = next((value for key, value in config.items() if key.lower() == "project"), None)
        if name == application:
            matches.append(settings.parent / (settings.parent.name + ".csproj"))
    if len(matches) != 1:
        raise ValueError("Missing or ambiguous Studio for " + application)
    return matches[0]


def application_catalog(root):
    applications = json.loads((root / "src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Front/wwwroot/applications.json")
                              .read_text(encoding="utf-8-sig"))
    names = [app["application"] for app in applications]
    if len(names) != len(set(names)) or any(not re.fullmatch(r"[A-Za-z0-9_.-]+", name) for name in names):
        raise ValueError("Invalid application catalog")
    return sorted(applications, key=lambda item: item["application"])


def restore_all(root):
    for app in application_catalog(root):
        name = app["application"]
        studio = studio_project(root, name)
        api = root / "src/CQRS/Infrastructure" / ("Yeshua." + name + ".CQRS.Infrastructure.Api")
        for project_path in (studio, api / (api.name + ".csproj")):
            subprocess.run(["dotnet", "restore", str(project_path), "--disable-parallel"], cwd=root, check=True, timeout=900)


def build_all(root, output, origin, configuration="Release", commit="UNSET", no_restore=False, application=None):
    address = urlsplit(origin)
    if address.scheme != "https" or not address.netloc or address.username or address.password \
            or address.path not in ("", "/") or address.query or address.fragment:
        raise ValueError("A fixed HTTPS gateway origin is required")
    origin = origin.rstrip("/")
    applications = application_catalog(root)
    if application is not None:
        applications = [app for app in applications if app["application"] == application]
        if not applications:
            raise ValueError("Unknown application: " + application)
    environment = {key: value for key, value in os.environ.items()
                   if not key.upper().startswith(("MYCONFIG__", "CONNECTIONSTRINGS__", "AGENTOAUTH__"))}
    environment.update({"AgentOAuth__ProfileJson": '{"Enabled":false}',
                        "YeshuaProcessing__Scope": "business-catalog-build",
                        "UploadTokens__SigningKey": "synthetic-business-catalog-build-key-not-for-runtime",
                        "JwtSettings__SecretKey": "synthetic-business-catalog-build-key-not-for-runtime",
                        "MYCONFIG__READCONECTIONSTRING": "", "MYCONFIG__WRITECONECTIONSTRING": "",
                        "MYCONFIG__CENTRALAUTHORIZATIONCONECTIONSTRING": ""})
    restore_arguments = ["--no-restore"] if no_restore else []

    def run(arguments, cwd):
        subprocess.run(arguments, cwd=cwd, env=environment, check=True, timeout=900)

    files, sources = {}, []
    with tempfile.TemporaryDirectory(prefix="yeshua-business-catalog-") as temporary:
        # Export from this build's binaries, not a running/stale local API's bin directory.
        binaries = {}
        for app in applications:
            name = app["application"]
            # Each host keeps its own dependency closure (including package versions).
            api_binaries = Path(temporary) / "bin" / name
            binaries[name] = api_binaries
            api_path = app["apiBasePath"]
            if not re.fullmatch(r"/apps/[A-Za-z0-9_.-]+/yapi", api_path):
                raise ValueError("Unsupported canonical application route: " + name)
            studio = studio_project(root, name)
            api = root / "src/CQRS/Infrastructure" / ("Yeshua." + name + ".CQRS.Infrastructure.Api")
            contract_directory = Path(temporary) / "contracts" / name
            contract_directory.mkdir(parents=True)
            declaration_path = contract_directory / "BusinessCatalog.json"
            run(["dotnet", "build", str(studio), "--configuration", configuration,
                 "-m:1", "--disable-build-servers", "-p:BuildInParallel=false", "-p:UseSharedCompilation=false",
                 "-p:WarningLevel=0", *restore_arguments], root)
            run(["dotnet", str(studio.parent / "bin" / configuration / "net8.0" / (studio.stem + ".dll")),
                 "--export-business-catalog", str(declaration_path)], root)
            declaration = json.loads(declaration_path.read_text(encoding="utf-8-sig"))
            if declaration["application"] != name:
                raise ValueError("Studio application mismatch: " + name)
            openapi = Path(temporary) / (name + ".json")
            run(["dotnet", "build", str(api / (api.name + ".csproj")), "--configuration", configuration,
                 "-m:1", "--disable-build-servers", "-p:BuildInParallel=false", "-p:UseSharedCompilation=false", "-p:WarningLevel=0",
                 "--output", str(api_binaries), "-p:YeshuaCommitSha=" + commit,
                 "-p:YeshuaApiContractDirectory=" + str(contract_directory), *restore_arguments], root)
            run(["dotnet", str(api_binaries / (api.name + ".dll")),
                 "--export-api-contract", str(openapi)], api)
            document = json.loads(openapi.read_text(encoding="utf-8-sig"))
            projected, exposures = from_dsl(document, declaration)
            files[name + ".openapi.json"] = projected
            sources.append({"application": name, "baseAddress": origin + api_path[:-len("yapi")],
                            "openApi": name + ".openapi.json", "exposures": exposures})
            print(f"{name}: {len(exposures)} published API operations (explicit exclusions applied)", flush=True)
        files["manifest.json"] = {"generatedBy": "Yeshua.Engine native API contracts", "sources": sources}
        output.mkdir(parents=True, exist_ok=True)
        for name, content in files.items():
            (output / name).write_text(json.dumps(content, ensure_ascii=False, indent=2, sort_keys=True) + "\n", encoding="utf-8")
        # Reuse this build's runtime adapter before discarding the temporary binaries.
        central = root / "src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Api"
        if "Central" in binaries:
            run(["dotnet", str(binaries["Central"] / "Yeshua.Central.CQRS.Infrastructure.Api.dll"),
                 "--validate-business-catalog", str(output)], central)
    print(f"Catalog complete: {len(sources)} applications", flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--build-all", action="store_true")
    parser.add_argument("--restore-only", action="store_true", help="Restore dependencies before an offline build")
    parser.add_argument("--repository-root", type=Path, default=Path(__file__).resolve().parents[2])
    parser.add_argument("--output", type=Path)
    parser.add_argument("--origin", default="https://playsis.com.br")
    parser.add_argument("--configuration", default="Release")
    parser.add_argument("--commit-sha", default="UNSET")
    parser.add_argument("--no-restore", action="store_true", help="Use previously restored packages for offline validation")
    parser.add_argument("--manifest", type=Path)
    parser.add_argument("--application")
    parser.add_argument("--openapi", type=Path)
    args = parser.parse_args()
    if args.restore_only:
        restore_all(args.repository_root.resolve())
        raise SystemExit(0)
    if args.build_all:
        if args.output is None:
            parser.error("--build-all requires --output")
        build_all(args.repository_root.resolve(), args.output.resolve(), args.origin, args.configuration, args.commit_sha, args.no_restore, args.application)
        raise SystemExit(0)
    if args.manifest is None or args.application is None or args.openapi is None:
        parser.error("Use --build-all --output, or the legacy --manifest --application --openapi projection")
    sources = json.loads(args.manifest.read_text(encoding="utf-8"))["sources"]
    source, = [s for s in sources if s["application"] == args.application]
    name = source["openApi"]
    if Path(name).name != name or not name.endswith(".json"):
        raise ValueError("Contract must be a JSON file beside the manifest")
    document = json.loads(args.openapi.read_text(encoding="utf-8-sig"))
    projected = project(document, {e["operationId"] for e in source["exposures"]})
    output = args.manifest.parent / name
    output.write_text(json.dumps(projected, ensure_ascii=False, indent=2, sort_keys=True) + "\n", encoding="utf-8")
    print(f"{source['application']}: {len(source['exposures'])} reviewed operations -> {output.name}")
