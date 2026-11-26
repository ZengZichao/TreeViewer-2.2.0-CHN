#!/usr/bin/env python3
"""Check source syntax, XAML structure, and localization formatting contracts."""

import argparse
import collections
import json
import re
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

HAN = re.compile(r"[\u3400-\u4dbf\u4e00-\u9fff]")
FORMAT = re.compile(r"\{\d+(?::[^{}]*)?\}")
ESCAPE = re.compile(r"\\(?:[nrt\\])")
TEXT_ATTRIBUTES = {
    "Content", "Text", "Title", "Header", "Watermark", "ToolTip.Tip",
    "Description", "PlaceholderText", "AutomationProperties.Name",
}
INTENTIONAL_PREFIXES = (
    "TreeViewer.", "resm:", "public ", "private ", "protected ", "internal ",
    "using ", "return ", "new ", "static ", "namespace ", "Assembly:",
    "Begin ", "begin ", "iVBORw0KGgo",
)
INTENTIONAL_SUBSTRINGS = (
    ".dll", ".json", ".gz", ".zip", ".exe", ".app", ".tbi", ".svg",
    ".pdf", ".png", ".ttf", ".ico", ".pdb", ".xml", ".config", ".rtf",
    ".desktop", ".plist", ".wxs", ".wxl", ".pubxml", ".csproj",
)
CONTROL_DEFAULT = re.compile(
    r"^(?:Id|TreeCollection|Window|InstanceStateData|Group|Expander|Button|Buttons|"
    r"CheckBox|Formatter|Label|ComboBox|TextBox|AttributeSelector|Attachment|"
    r"NumericUpDown(?:ByNode)?|Slider|Font|Point|Colour|Dash|FileSize|Markdown|"
    r"SourceCode|AttributeType):"
)
INTENTIONAL_EXACT = {
    "User-Agent", "value-header", "Open Sans", "Roboto Mono", "Courier-Bold",
    "Courier-BoldOblique", "Courier-Oblique", "Helvetica-Bold",
    "Helvetica-BoldOblique", "Helvetica-Oblique", "Times Roman", "Times-Bold",
    "Times-BoldItalic", "Times-Italic", "Times-Roman",
    "The quick brown fox jumps over the lazy dog",
}


def csharp_tokens(source):
    tokens = []
    strings = []
    errors = []
    i = 0
    while i < len(source):
        if source.startswith("//", i):
            end = source.find("\n", i + 2)
            i = len(source) if end < 0 else end + 1
            continue
        if source.startswith("/*", i):
            end = source.find("*/", i + 2)
            if end < 0:
                errors.append(f"unterminated comment at offset {i}")
                break
            i = end + 2
            continue
        if source[i] == "@":
            if source.startswith("@\"", i):
                start = i
                i += 2
                value = []
                while i < len(source):
                    if source.startswith("\"\"", i):
                        value.append('"')
                        i += 2
                    elif source[i] == '"':
                        i += 1
                        break
                    else:
                        value.append(source[i])
                        i += 1
                else:
                    errors.append(f"unterminated verbatim string at offset {start}")
                strings.append("".join(value))
                tokens.append("<string>")
                continue
            if source.startswith("@$\"", i) or source.startswith("$@\"", i):
                start = i
                i += 3
                value = []
                while i < len(source):
                    if source.startswith("\"\"", i):
                        value.append('"')
                        i += 2
                    elif source[i] == '"':
                        i += 1
                        break
                    else:
                        value.append(source[i])
                        i += 1
                else:
                    errors.append(f"unterminated interpolated string at offset {start}")
                strings.append("".join(value))
                tokens.append("<string>")
                continue
        if source[i] == '"' or (source[i] == "$" and i + 1 < len(source) and source[i + 1] == '"'):
            start = i
            interpolated = source[i] == "$"
            i += 2 if interpolated else 1
            value = []
            while i < len(source):
                if source[i] == "\\":
                    if i + 1 >= len(source):
                        errors.append(f"unterminated escape at offset {i}")
                        break
                    value.append(source[i:i + 2])
                    i += 2
                elif source[i] == '"':
                    i += 1
                    break
                else:
                    value.append(source[i])
                    i += 1
            else:
                errors.append(f"unterminated string at offset {start}")
            strings.append("".join(value))
            tokens.append("<string>")
            continue
        if source[i] == "'":
            start = i
            i += 1
            while i < len(source):
                if source[i] == "\\":
                    i += 2
                elif source[i] == "'":
                    i += 1
                    break
                else:
                    i += 1
            else:
                errors.append(f"unterminated character at offset {start}")
            tokens.append("<char>")
            continue
        identifier = re.match(r"[A-Za-z_\u0080-\uffff][\w\u0080-\uffff]*", source[i:])
        if identifier:
            token = identifier.group(0)
            if HAN.search(token):
                errors.append(f"Chinese character in code identifier at offset {i}: {token}")
            tokens.append(token)
            i += len(token)
            continue
        number = re.match(r"(?:0[xX][0-9a-fA-F]+|0[bB][01]+|\d+(?:\.\d+)?(?:[eE][+-]?\d+)?)(?:[fFdDmMuUlL]+)?", source[i:])
        if number:
            tokens.append(number.group(0))
            i += len(number.group(0))
            continue
        tokens.append(source[i])
        i += 1
    return tokens, strings, errors


def normalized_code_tokens(tokens):
    """Ignore formatting and the expected Zh.T wrapper when comparing logic."""
    filtered = [token for token in tokens if not token.isspace()]
    normalized = []
    index = 0
    while index < len(filtered):
        if filtered[index:index + 6] == ["Zh", ".", "T", "(", "<string>", ")"]:
            normalized.append("<localized-string>")
            index += 6
        else:
            normalized.append(filtered[index])
            index += 1
    return normalized


def xml_shape(source):
    try:
        root = ET.fromstring(source)
    except ET.ParseError as error:
        return None, [f"XML parse error: {error}"]
    errors = []
    shape = []

    def visit(element, path):
        local = element.tag.rsplit("}", 1)[-1]
        shape.append((path, local))
        for key in sorted(element.attrib):
            value = element.attrib[key]
            local_key = key.rsplit("}", 1)[-1]
            shape.append((path, "attribute", key))
            if local_key not in TEXT_ATTRIBUTES:
                shape.append((path, "attribute-value", key, value))
        text = (element.text or "").strip()
        if text:
            shape.append((path, "text-present"))
        for index, child in enumerate(element):
            visit(child, f"{path}/{local}[{index}]")

    visit(root, "/")
    return shape, errors


def strings_contract(strings):
    formats = collections.Counter()
    escapes = collections.Counter()
    for value in strings:
        formats.update(FORMAT.findall(value))
        escapes.update(ESCAPE.findall(value))
    return formats, escapes


def unchanged_english_strings(before_strings, after_strings):
    before = collections.Counter(before_strings)
    after = collections.Counter(after_strings)
    unchanged = []
    for value, count in sorted((before & after).items()):
        words = re.findall(r"[A-Za-z]{2,}", value)
        if len(words) < 2 or len(value) < 8:
            continue
        if re.fullmatch(r"[0-9a-fA-F]{8}(?:-[0-9a-fA-F]{4}){3}-[0-9a-fA-F]{12}", value) or value == "Giorgio Bianchini":
            continue
        if any(marker in value for marker in ("://", "/", "\\", "_", "{Binding", "{{")):
            continue
        if value in INTENTIONAL_EXACT or value.startswith(INTENTIONAL_PREFIXES):
            continue
        if any(marker in value for marker in INTENTIONAL_SUBSTRINGS) or CONTROL_DEFAULT.match(value):
            continue
        unchanged.append({"text": value, "occurrences": count})
    return unchanged


def load_translations(root):
    translations = {}
    errors = []

    def unique_object(pairs):
        result = {}
        for key, value in pairs:
            if key in result:
                errors.append(f"Duplicate localization key: {key}")
            result[key] = value
        return result

    for path in sorted((root / "src/TreeViewer/Assets/Localization").glob("*.json")):
        try:
            data = json.loads(path.read_text(encoding="utf-8-sig"), object_pairs_hook=unique_object)
        except (OSError, ValueError) as error:
            errors.append(f"{path.name}: {error}")
            continue
        if not isinstance(data, dict) or not all(isinstance(key, str) and isinstance(value, str) for key, value in data.items()):
            errors.append(f"{path.name}: expected a flat string-to-string object")
            continue
        for key, value in data.items():
            translations[key] = value
            if not value.strip():
                errors.append(f"{path.name}: empty translation for {key!r}")
            if strings_contract([key]) != strings_contract([value]):
                errors.append(f"{path.name}: formatting contract changed for {key!r}")
    return translations, errors


def xml_text_values(source):
    try:
        root = ET.fromstring(source)
    except ET.ParseError:
        return []
    values = []
    for element in root.iter():
        for key in sorted(element.attrib):
            if key.rsplit("}", 1)[-1] in TEXT_ATTRIBUTES:
                values.append(element.attrib[key])
        if (element.text or "").strip():
            values.append(element.text.strip())
    return values


def is_english_candidate(value):
    return not value.lstrip().startswith("{") and len(re.findall(r"[A-Za-z]{2,}", value)) >= 2 and len(value) >= 8 and not any(marker in value for marker in ("://", "/", "\\", "_", "{Binding", "{{"))


def unchanged_xmldoc_blocks(before, after):
    def blocks(source):
        result = []
        current = []
        for line in source.splitlines() + [""]:
            stripped = line.lstrip()
            if stripped.startswith("///"):
                current.append(stripped[3:].strip())
            elif current:
                result.append(" ".join(current))
                current = []
        return result

    before_blocks = blocks(before)
    after_blocks = set(blocks(after))
    unchanged = []
    for block in before_blocks:
        text = re.sub(r"<[^>]+>", " ", block).strip()
        if block in after_blocks and not HAN.search(text) and is_english_candidate(text):
            unchanged.append(text)
    return unchanged


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--original", type=Path, default=Path(__file__).resolve().parent.parent.parent / "TreeViewer-2.2.0-ENG")
    parser.add_argument("--localized", type=Path, default=Path(__file__).resolve().parent.parent)
    parser.add_argument("--json", type=Path)
    args = parser.parse_args()
    issues = []
    translations, translation_errors = load_translations(args.localized)
    issues.extend({"error": error} for error in translation_errors)
    checked = 0
    string_sequence_warnings = []
    token_difference_warnings = []
    unchanged_english_warnings = []
    unchanged_xaml_warnings = []
    unchanged_xmldoc_warnings = []
    for original in sorted(args.original.glob("src/**/*")):
        if original.suffix.lower() not in {".cs", ".xaml", ".axaml"} or not original.is_file():
            continue
        localized = args.localized / original.relative_to(args.original)
        checked += 1
        if not localized.is_file():
            issues.append({"file": str(original.relative_to(args.original)), "error": "missing localized file"})
            continue
        before = original.read_text(encoding="utf-8-sig")
        after = localized.read_text(encoding="utf-8-sig")
        if original.suffix.lower() == ".cs":
            before_tokens, before_strings, before_errors = csharp_tokens(before)
            after_tokens, after_strings, after_errors = csharp_tokens(after)
            issues.extend({"file": str(original.relative_to(args.original)), "error": error} for error in before_errors + after_errors)
            before_code = normalized_code_tokens(before_tokens)
            after_code = normalized_code_tokens(after_tokens)
            if before_code != after_code:
                index = next((i for i, pair in enumerate(zip(before_code, after_code)) if pair[0] != pair[1]), min(len(before_code), len(after_code)))
                token_difference_warnings.append({
                    "file": str(original.relative_to(args.original)),
                    "warning": "normalized executable tokens differ from original; review localization integration and compile",
                    "token_index": index,
                    "original": before_code[max(0, index - 4):index + 5],
                    "localized": after_code[max(0, index - 4):index + 5],
                })
            before_formats, before_escapes = strings_contract(before_strings)
            after_formats, after_escapes = strings_contract(after_strings)
            if before_formats - after_formats:
                issues.append({"file": str(original.relative_to(args.original)), "error": "original format placeholders missing", "original": dict(before_formats), "localized": dict(after_formats)})
            if before_escapes - after_escapes:
                issues.append({"file": str(original.relative_to(args.original)), "error": "original string escapes missing", "original": dict(before_escapes), "localized": dict(after_escapes)})
            docs = unchanged_xmldoc_blocks(before, after)
            if docs:
                unchanged_xmldoc_warnings.append({"file": str(original.relative_to(args.original)), "blocks": docs})
            unchanged = unchanged_english_strings(before_strings, after_strings)
            if unchanged:
                runtime_scope = original.relative_to(args.original).parts[:2] in {("src", "TreeViewer"), ("src", "Modules")}
                for item in unchanged:
                    item["runtime_translation_available"] = runtime_scope and item["text"] in translations
                unchanged_english_warnings.append({"file": str(original.relative_to(args.original)), "strings": unchanged})
            if len(before_strings) != len(after_strings):
                string_sequence_warnings.append({"file": str(original.relative_to(args.original)), "original": len(before_strings), "localized": len(after_strings)})
        else:
            before_shape, before_errors = xml_shape(before)
            after_shape, after_errors = xml_shape(after)
            issues.extend({"file": str(original.relative_to(args.original)), "error": error} for error in before_errors + after_errors)
            if before_shape is not None and after_shape is not None and before_shape != after_shape:
                index = next((i for i, pair in enumerate(zip(before_shape, after_shape)) if pair[0] != pair[1]), min(len(before_shape), len(after_shape)))
                issues.append({"file": str(original.relative_to(args.original)), "error": "XAML structure or non-text attribute changed", "shape_index": index, "original": before_shape[max(0, index - 3):index + 4], "localized": after_shape[max(0, index - 3):index + 4]})
            before_text = xml_text_values(before)
            after_text = xml_text_values(after)
            if len(before_text) == len(after_text):
                missing = sorted({value for value, translated in zip(before_text, after_text) if value == translated and is_english_candidate(value) and value not in translations})
                if missing:
                    unchanged_xaml_warnings.append({"file": str(original.relative_to(args.original)), "strings": missing})
    report = {"checked_files": checked, "translation_entries": len(translations), "issues": issues, "string_count_warnings": string_sequence_warnings, "token_difference_warnings": token_difference_warnings, "unchanged_english_warnings": unchanged_english_warnings, "unchanged_xaml_warnings": unchanged_xaml_warnings, "unchanged_xmldoc_warnings": unchanged_xmldoc_warnings, "passed": not issues}
    if args.json:
        args.json.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"Checked {checked} source files: {len(issues)} contract violations, {len(string_sequence_warnings)} string-count warnings, {len(token_difference_warnings)} code-difference reviews")
    english_count = sum(len(item["strings"]) for item in unchanged_english_warnings)
    unresolved_count = sum(not item["runtime_translation_available"] for group in unchanged_english_warnings for item in group["strings"])
    xaml_count = sum(len(item["strings"]) for item in unchanged_xaml_warnings)
    print(f"Unchanged multiword English literals requiring review: {english_count} across {len(unchanged_english_warnings)} files; without runtime mapping: {unresolved_count}")
    print(f"Runtime translation entries: {len(translations)}; unchanged unmapped XAML strings: {xaml_count} across {len(unchanged_xaml_warnings)} files")
    xmldoc_count = sum(len(item["blocks"]) for item in unchanged_xmldoc_warnings)
    print(f"Unchanged English XML documentation blocks: {xmldoc_count} across {len(unchanged_xmldoc_warnings)} files")
    for issue in issues[:40]:
        print(json.dumps(issue, ensure_ascii=False))
    if len(issues) > 40:
        print(f"... {len(issues) - 40} more issues")
    return 0 if not issues else 1


if __name__ == "__main__":
    sys.exit(main())
