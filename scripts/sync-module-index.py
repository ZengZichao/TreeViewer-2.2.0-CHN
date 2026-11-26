#!/usr/bin/env python3
"""Synchronize module index, runtime metadata, and the Chinese module catalog."""

import argparse
import gzip
import json
import re
import sys
from pathlib import Path

CONSTANT = re.compile(r'public\s+const\s+string\s+(Name|HelpText|Id|Author)\s*=\s*("(?:[^"\\]|\\.)*")\s*;', re.ASCII)
MODULE_TYPE_NAMES = (
    "FileType",
    "LoadFile",
    "Transformer",
    "FurtherTransformation",
    "Coordinate",
    "Plotting",
    "SelectionAction",
    "Action",
    "MenuAction",
)
CATALOG_ROW = re.compile(
    r'^\| \[([^\]]+)\]\(([0-9a-f-]{36})\) \| '
    r'([0-9]+(?:\.[0-9]+){0,2}) \| ([^|]+?) \| (.*?) \| '
    r'`([^`]+)` \| `([0-9a-f-]{36})` \|$',
    re.MULTILINE,
)


def decode_literal(literal):
    return json.loads(literal)


def source_metadata(root):
    metadata = {}
    for source in sorted((root / "src/Modules").glob("*.cs")):
        text = source.read_text(encoding="utf-8-sig")
        values = {name: decode_literal(literal) for name, literal in CONSTANT.findall(text)}
        missing = {"Name", "HelpText", "Id", "Author"} - values.keys()
        if missing:
            raise ValueError(f"{source.name}: missing constants {sorted(missing)}")
        if values["Id"] in metadata:
            raise ValueError(f"Duplicate module Id {values['Id']}: {source.name} and {metadata[values['Id']][0]}")
        metadata[values["Id"]] = (source.name, values)
    return metadata


def markdown_cell(value):
    return str(value).replace("|", "\\|").replace("\r\n", "\n").replace("\r", "\n").replace("\n", "<br>")


def render_catalog_row(entry):
    module_type = entry["ModuleType"]
    if isinstance(module_type, int):
        module_type = MODULE_TYPE_NAMES[module_type]
    return (
        f"| [{markdown_cell(entry['Name'])}]({entry['Id']}) | "
        f"{markdown_cell(entry['Version'])} | {markdown_cell(entry['Author'])} | "
        f"{markdown_cell(entry['HelpText'])} | `{module_type}` | `{entry['Id']}` |"
    )


def synchronize_catalog(path, index):
    text = path.read_text(encoding="utf-8-sig")
    matches = list(CATALOG_ROW.finditer(text))
    indexed = {entry["Id"]: entry for entry in index}
    catalogued = {match.group(2): match for match in matches}
    if len(catalogued) != len(matches):
        raise ValueError(f"{path}: duplicate module IDs in catalog table")
    if catalogued.keys() != indexed.keys():
        missing = sorted(indexed.keys() - catalogued.keys())
        extra = sorted(catalogued.keys() - indexed.keys())
        raise ValueError(f"{path}: catalog ID mismatch (missing={missing}, extra={extra})")

    changed = 0
    output = []
    previous = 0
    for match in matches:
        output.append(text[previous:match.start()])
        rendered = render_catalog_row(indexed[match.group(2)])
        output.append(rendered)
        if match.group(0) != rendered:
            changed += 1
        previous = match.end()
    output.append(text[previous:])
    return "".join(output), changed


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parent.parent)
    parser.add_argument("--original", type=Path, default=Path(__file__).resolve().parent.parent.parent / "TreeViewer-2.2.0-ENG")
    parser.add_argument("--write", action="store_true", help="Write changes; without this flag only verify")
    args = parser.parse_args()
    root = args.root.resolve()
    original_root = args.original.resolve()
    metadata = source_metadata(root)
    original_metadata = source_metadata(original_root)
    runtime_path = root / "src/TreeViewer/Assets/Localization/ui-modules.json"
    runtime = json.loads(runtime_path.read_text(encoding="utf-8-sig"))
    index_path = root / "Modules/modules.json.gz"
    with gzip.open(index_path, "rt", encoding="utf-8") as stream:
        index = json.load(stream)
    indexed_ids = {entry["Id"] for entry in index}
    errors = []
    if indexed_ids != metadata.keys():
        errors.append(f"Id mismatch: missing from source {sorted(indexed_ids - metadata.keys())}; missing from index {sorted(metadata.keys() - indexed_ids)}")
    changed = 0
    runtime_updates = {}
    runtime_conflicts = []
    untranslated = []
    for entry in index:
        if entry["Id"] not in metadata:
            continue
        source_name, values = metadata[entry["Id"]]
        for key in ("Name", "HelpText", "Author"):
            if entry[key] != values[key]:
                changed += 1
                entry[key] = values[key]
        if not re.search(r"[\u3400-\u9fff]", entry["HelpText"]):
            untranslated.append(f"{source_name}: HelpText has no Chinese text")
        for key in ("Name", "HelpText"):
            original_value = original_metadata[values["Id"]][1][key]
            previous_translation = runtime_updates.setdefault(original_value, values[key])
            if previous_translation != values[key]:
                runtime_conflicts.append(
                    f"{source_name}: original string {original_value!r} has conflicting Chinese translations "
                    f"{previous_translation!r} and {values[key]!r}"
                )
            if runtime.get(original_value) != values[key] and not args.write:
                untranslated.append(f"{source_name}: runtime ui-modules.json mapping missing or inconsistent for {original_value!r}")

    errors.extend(runtime_conflicts)
    catalog_path = root / "Modules/Readme.md"
    catalog_text, catalog_changed = synchronize_catalog(catalog_path, index)
    if catalog_changed and not args.write:
        errors.append(f"{catalog_path.relative_to(root).as_posix()}: {catalog_changed} catalog rows need synchronization")
    errors.extend(untranslated)
    if errors:
        for error in errors:
            print(error, file=sys.stderr)
        return 1
    if args.write:
        pending_runtime = {key: value for key, value in runtime_updates.items() if runtime.get(key) != value}
        runtime_changed = len(pending_runtime)
        if runtime_changed:
            runtime.update(pending_runtime)
            runtime_temporary = runtime_path.with_suffix(".json.tmp")
            runtime_temporary.write_text(json.dumps(runtime, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            runtime_temporary.replace(runtime_path)
        temporary = index_path.with_suffix(".json.gz.tmp")
        with gzip.GzipFile(filename="", mode="wb", fileobj=temporary.open("wb"), mtime=0) as stream:
            stream.write(json.dumps(index, ensure_ascii=False, indent=2).encode("utf-8"))
        temporary.replace(index_path)
        if catalog_changed:
            catalog_temporary = catalog_path.with_suffix(".md.tmp")
            catalog_temporary.write_text(catalog_text, encoding="utf-8")
            catalog_temporary.replace(catalog_path)
        print(f"Synchronized {len(index)} module entries ({changed} metadata fields, {runtime_changed} runtime mappings, {catalog_changed} catalog rows updated)")
    else:
        print(f"Verified {len(index)} module entries and catalog rows; {changed} metadata fields need synchronization")
    return 0 if args.write or changed == 0 else 1


if __name__ == "__main__":
    sys.exit(main())
