#!/usr/bin/env python3
"""Project reviewed operations from the application's ordinary Swagger export.

No network, credentials or schema inference. The manifest is reviewed in Git;
unlisted operations never become executable merely by appearing in Swagger.
"""
import argparse
import copy
import json
from pathlib import Path


def project(document, operation_ids):
    result = {"openapi": document["openapi"], "info": document["info"], "paths": {}}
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
    result["components"] = {"schemas": {}, "securitySchemes": copy.deepcopy(document["components"]["securitySchemes"])}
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


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--manifest", type=Path, required=True)
    parser.add_argument("--application", required=True)
    parser.add_argument("--openapi", type=Path, required=True)
    args = parser.parse_args()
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
