#!/usr/bin/env python3
"""Read-only verification for the TreeViewer 2.2.0 bilingual documentation set."""

import argparse
import collections
import hashlib
import html
import importlib.util
import json
import os
import re
import sys
import unicodedata
import zipfile
from pathlib import Path
from urllib.parse import unquote, urlsplit

ROOT = Path(__file__).resolve().parent.parent
DEFAULT_ORIGINAL = ROOT.parent / "TreeViewer-2.2.0-ENG"

_PACKAGE_SPEC = importlib.util.spec_from_file_location(
    "treeviewer_package_release", ROOT / "scripts" / "package-release.py"
)
if _PACKAGE_SPEC is None or _PACKAGE_SPEC.loader is None:
    raise RuntimeError("cannot load scripts/package-release.py")
_PACKAGE_RELEASE = importlib.util.module_from_spec(_PACKAGE_SPEC)
_PACKAGE_SPEC.loader.exec_module(_PACKAGE_RELEASE)
ARCHIVE_ROOT = _PACKAGE_RELEASE.ARCHIVE_ROOT
REQUIRED_RELEASE_FILES = tuple(_PACKAGE_RELEASE.REQUIRED_FILES)

GENERATED_SOURCE_DIRECTORIES = {
    "bin",
    "obj",
    ".vs",
    ".git",
    "node_modules",
    "__pycache__",
    ".pytest_cache",
    "testresults",
}
HAN = re.compile(r"[\u3400-\u4dbf\u4e00-\u9fff]")
GUID = re.compile(r"^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$")
MACHINE_PATH = re.compile(
    r"(?i)\b[A-Z]:[\\/](?:Users[\\/][^\\/\s]+|[^\\/\s]+[\\/](?:Download|下载)[\\/])"
    r"|/(?:home|Users)/[^/\s]+"
)

REQUIRED_DOCS = [
    "README.md",
    "README_zh-CN.md",
    "CONTRIBUTING.md",
    "CHANGELOG-zh-CN.md",
    "Modules/Readme.md",
    "docs/README.md",
    "docs/安装.md",
    "docs/使用指南.md",
    "docs/命令行.md",
    "docs/命令行脚本与交互提示.md",
    "docs/全局设置.md",
    "docs/模块目录.md",
    "docs/模块开发.md",
    "docs/模块本地化与签名.md",
    "docs/构建与发布.md",
    "docs/翻译规范.md",
    "docs/汉化版差异与验证.md",
    "docs/发布与产物验证.md",
    "docs/维护与验证.md",
    "docs/平台兼容性与安全.md",
    "docs/常见问题.md",
    "docs/许可与引用.md",
]

LEGAL_HASHES = {
    "LICENSE": "0d96a4ff68ad6d4b6f1f30f713b18d5184912ba8dd389f86aa7710db079abcb0",
    "Licence.rtf": "456f42232ff7aac08b79a3828272a38840a19a8ce640bf45a271c6b4c5acf340",
    "CITATION.cff": "cd3917e9f40880517d86faf2d411ef9fb5bc4d5630f6c6ebc3bbca4c7f9d0ed6",
}

BUILD_SCRIPTS = [
    "BuildRelease.cmd",
    "BuildBinaries-Win-x64.cmd",
    "BuildBinaries-Linux-x64.sh",
    "BuildBinaries-Mac-x64.sh",
    "BuildBinaries-Mac-arm64.sh",
    "BuildRepositoryModuleDatabase.cmd",
]

TYPE_LABELS = {
    "FileType": "文件类型",
    "LoadFile": "加载文件",
    "Transformer": "转换器",
    "FurtherTransformation": "进一步转换",
    "Coordinate": "坐标",
    "Plotting": "绘图操作",
    "SelectionAction": "选择操作",
    "Action": "操作",
    "MenuAction": "菜单操作",
}

REQUIRED_MARKERS = {
    "README.md": [
        "# TreeViewer 2.2.0",
        "Simplified Chinese Localization",
        "Giorgio Bianchini",
        "University of Bristol",
        "2026-11-26",
        "https://github.com/arklumpus/TreeViewer",
        "README_zh-CN.md",
        "## About",
        "## Localization scope",
        "## Documentation",
        "## Installation",
        "### Windows",
        "### macOS",
        "### Linux",
        "## Getting started",
        "## Build from source",
        "## Verification",
        "## Troubleshooting and known limitations",
        "## License and attribution",
        "### Corresponding source",
        "### Third-party components",
        "NOTICE.txt",
        "THIRD-PARTY-NOTICES.txt",
        "LICENSE",
        "CITATION.cff",
    ],
    "README_zh-CN.md": ["## 项目介绍", "### Windows", "### macOS", "### Linux", "## 入门", "## 故障排查与已知问题", "## 从源码构建", "## 许可与引用"],
    "docs/安装.md": ["## 2. Windows", "## 3. macOS", "## 4. Linux", "## 5. 离线安装", "## 6. 无管理员权限"],
    "docs/使用指南.md": ["## 9. 文件关联", "## 11. 安全使用", "## 12. 故障排查"],
    "docs/命令行.md": ["## 2. 主程序启动参数", "## 14. 安全边界", "25 个交互式命令"],
    "docs/模块目录.md": ["99 个模块", "modules.tar.gz", "Readme.pdf"],
    "docs/模块开发.md": ["## 3. 九种模块类型", "## 9. 签名", "BuildRepositoryModuleDatabase"],
    "docs/构建与发布.md": ["Win-x64", "Linux-x64", "Mac-x64", "Mac-arm64", "Binary/Win-x64", "Binary/Linux-x64"],
    "docs/翻译规范.md": ["ui-modules.json", "ui-xaml.json", "ui-csharp.json", "占位符", "用户数据"],
    "docs/汉化版差异与验证.md": ["现有本地化诊断脚本", "当前 Windows 产物核对", "验证方法"],
    "docs/许可与引用.md": ["AGPL", "AGPL-3.0-only", "Sánchez-Baracaldo", "10.5281/zenodo.7768344"],
    "CONTRIBUTING.md": ["## 3. 文档贡献", "## 4. 翻译贡献", "## 5. 模块贡献", "python -B scripts/verify-docs.py"],
}


def sha256_file(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def iter_files(root, excluded_directories=()):
    excluded = {name.casefold() for name in excluded_directories}
    for directory, directories, files in os.walk(root, onerror=lambda error: None):
        directories[:] = sorted(name for name in directories if name.casefold() not in excluded)
        files.sort()
        for name in files:
            yield Path(directory) / name


def source_tree_digest(root):
    digest = hashlib.sha256()
    count = 0
    total = 0
    source = root / "src"
    if not source.is_dir():
        return None, 0, 0
    for path in sorted(iter_files(source, GENERATED_SOURCE_DIRECTORIES)):
        if not path.is_file():
            continue
        relative = path.relative_to(root).as_posix().encode("utf-8")
        data = path.read_bytes()
        digest.update(len(relative).to_bytes(8, "big"))
        digest.update(relative)
        digest.update(len(data).to_bytes(8, "big"))
        digest.update(data)
        count += 1
        total += len(data)
    return digest.hexdigest(), count, total


def read_utf8(path):
    return path.read_text(encoding="utf-8-sig")


def github_slug(heading):
    text = re.sub(r"<[^>]*>", "", heading)
    text = html.unescape(text)
    text = re.sub(r"!\[([^\]]*)\]\([^)]*\)", r"\1", text)
    text = re.sub(r"\[([^\]]+)\]\([^)]*\)", r"\1", text)
    text = re.sub(r"\[([^\]]+)\]\[[^\]]*\]", r"\1", text)
    text = re.sub(r"\\([\\`*{}\[\]()#+\-.!_>])", r"\1", text)
    text = re.sub(r"[`*]", "", text).strip().lower()
    characters = []
    for character in text:
        category = unicodedata.category(character)
        if character.isspace() or character in "-_" or category[0] in "LNM":
            characters.append(character)
    return re.sub(r"\s", "-", "".join(characters))


def markdown_anchors(path):
    lines = read_utf8(path).splitlines()
    anchors = set()
    for match in re.finditer(
        r"<[^>]*\b(?:id|name)\s*=\s*(['\"])(.*?)\1[^>]*>",
        "\n".join(lines),
        re.IGNORECASE | re.DOTALL,
    ):
        anchors.add(html.unescape(match.group(2)))

    headings = []
    fence_character = None
    fence_length = 0
    atx_heading = re.compile(r"^[ ]{0,3}#{1,6}[ \t]+(.+?)(?:[ \t]+#+)?[ \t]*$")
    opening_fence = re.compile(r"^[ ]{0,3}(`{3,}|~{3,})")
    setext_underline = re.compile(r"^[ ]{0,3}(?:=+|-+)[ \t]*$")

    for index, line in enumerate(lines):
        if fence_character is not None:
            if re.match(
                rf"^[ ]{{0,3}}{re.escape(fence_character)}{{{fence_length},}}[ \t]*$",
                line,
            ):
                fence_character = None
            continue

        fence = opening_fence.match(line)
        if fence:
            marker = fence.group(1)
            fence_character = marker[0]
            fence_length = len(marker)
            continue

        heading = atx_heading.match(line)
        if heading:
            headings.append(heading.group(1))
            continue

        if (
            index + 1 < len(lines)
            and line.strip()
            and setext_underline.match(lines[index + 1])
        ):
            headings.append(line.strip())

    counts = collections.Counter()
    for heading in headings:
        base = github_slug(heading)
        if not base:
            continue
        duplicate = counts[base]
        anchors.add(base if duplicate == 0 else f"{base}-{duplicate}")
        counts[base] += 1
    return anchors


def parse_english_modules(path):
    text = read_utf8(path)
    pattern = re.compile(
        r"^### \[(.*?)\]\(([0-9a-f-]{36})\)\s+"
        r"_Version (.*?), by (.*?)_\s+"
        r"\*\*Description\*\*: (.*?)\s+"
        r"\*\*Module type\*\*: (.*?)\s+"
        r"\*\*Module ID\*\*: `([0-9a-f-]{36})`",
        re.MULTILINE | re.DOTALL,
    )
    rows = []
    for name, module_id, version, author, description, module_type, second_id in pattern.findall(text):
        rows.append({
            "name": name.strip(),
            "id": module_id,
            "version": version.strip(),
            "author": author.strip(),
            "description": " ".join(description.split()),
            "type": module_type.strip(),
        })
    return rows


def parse_chinese_modules(path):
    text = read_utf8(path)
    pattern = re.compile(
        r"^\| \[([^\]]+)\]\(([0-9a-f-]{36})\) \| "
        r"([0-9]+(?:\.[0-9]+){0,2}) \| ([^|]+?) \| (.*?) \| "
        r"`([^`]+)` \| `([0-9a-f-]{36})` \|$",
        re.MULTILINE,
    )
    rows = []
    for name, module_id, version, author, description, module_type, second_id in pattern.findall(text):
        rows.append({
            "name": name.strip(),
            "id": module_id,
            "version": version.strip(),
            "author": author.strip(),
            "description": description.strip(),
            "type": module_type.strip(),
        })
    return rows


def extract_commands(root):
    source = read_utf8(root / "src/TreeViewerCommandLine/Commands.cs")
    classes = re.findall(r"new (\w+Command)\(\)", source)
    commands = []
    for class_name in classes:
        path = root / "src/TreeViewerCommandLine/Commands" / f"{class_name}.cs"
        if not path.is_file():
            candidates = [
                candidate
                for candidate in (root / "src/TreeViewerCommandLine/Commands").glob("*Command.cs")
                if re.search(rf"class\s+{re.escape(class_name)}\b", read_utf8(candidate))
            ]
            if len(candidates) != 1:
                raise ValueError(f"cannot locate command class {class_name}")
            path = candidates[0]
        text = read_utf8(path)
        commands.extend(re.findall(r'PrimaryCommand\s*=>\s*"([^"]+)"', text))
    commands = list(dict.fromkeys(commands))
    return classes, commands


def extract_startup_options(root):
    text = read_utf8(root / "src/TreeViewer/CoreClasses/Program.cs")
    start = text.find("OptionSet argParser")
    end = text.find("List<string> unrecognised", start)
    block = text[start:end]
    prototypes = re.findall(r'^\s*\{\s*"([^"]+)"', block, re.MULTILINE)
    long_options = []
    for prototype in prototypes:
        long_name = prototype.split("|", 1)[-1]
        long_name = long_name.split(":", 1)[0].split("=", 1)[0]
        long_options.append(long_name)
    return prototypes, long_options


def check_markdown_links(doc, errors, anchor_cache):
    text = read_utf8(doc)
    for target in re.findall(r"!?\[[^\]]*\]\(([^)]+)\)", text):
        target = target.strip()
        if not target or target.startswith("<"):
            continue
        parsed = urlsplit(target)
        if parsed.scheme or parsed.netloc:
            continue
        path_text = unquote(parsed.path)
        if not path_text and not parsed.fragment:
            continue
        candidate = (doc.parent / path_text).resolve() if path_text else doc.resolve()
        if not candidate.exists():
            errors.append(f"broken local link: {doc.relative_to(ROOT)} -> {target}")
            continue
        if not parsed.fragment or candidate.suffix.casefold() not in {".md", ".markdown"}:
            continue
        fragment = unquote(parsed.fragment)
        if candidate not in anchor_cache:
            anchor_cache[candidate] = markdown_anchors(candidate)
        if fragment not in anchor_cache[candidate]:
            errors.append(f"broken local anchor: {doc.relative_to(ROOT)} -> {target}")


def check_zip(root, warnings, errors, strict):
    archive = root / "TreeViewer-2.2.0-zh-CN-win-x64.zip"
    required = list(REQUIRED_RELEASE_FILES)
    if not archive.is_file():
        if strict:
            errors.append("Chinese Windows ZIP is absent; release contents were not checked")
        return {"archive": archive.relative_to(root).as_posix(), "checked": False, "missing": []}
    missing = []
    with zipfile.ZipFile(archive) as zipped:
        names = set(zipped.namelist())
        bad_member = zipped.testzip()
        if bad_member:
            errors.append(f"current Chinese Windows ZIP failed CRC verification: {bad_member}")
        prefix = ARCHIVE_ROOT + "/"
        for name in required:
            if prefix + name not in names:
                missing.append(name)
    for name in missing:
        message = f"current Chinese Windows ZIP is missing {name}"
        (errors if strict else warnings).append(message)
    return {
        "archive": archive.relative_to(root).as_posix(),
        "sha256": sha256_file(archive),
        "entries": len(names),
        "missing": missing,
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--original", type=Path, default=DEFAULT_ORIGINAL)
    parser.add_argument("--json", type=Path, help="write a JSON report")
    parser.add_argument("--source-sha256", help="optionally compare src/** with this tree hash")
    parser.add_argument("--strict-release", action="store_true", help="require the Windows ZIP and treat release-package omissions as errors")
    args = parser.parse_args()

    errors = []
    warnings = []
    checks = 0
    source_before = source_tree_digest(ROOT)
    documents = {}
    anchor_cache = {}

    for relative in REQUIRED_DOCS:
        path = ROOT / relative
        if not path.is_file():
            errors.append(f"missing required document: {relative}")
            continue
        try:
            text = read_utf8(path)
        except UnicodeDecodeError as error:
            errors.append(f"document is not valid UTF-8: {relative}: {error}")
            continue
        documents[relative] = text
        checks += 1
        if "\ufffd" in text:
            errors.append(f"replacement character in document: {relative}")
        if len(HAN.findall(text)) < 80:
            errors.append(f"insufficient Chinese content: {relative}")
        if sum(1 for line in text.splitlines() if line.lstrip().startswith("```")) % 2:
            errors.append(f"unbalanced Markdown code fences: {relative}")
        if MACHINE_PATH.search(text):
            errors.append(f"machine-specific path in document: {relative}")
        check_markdown_links(path, errors, anchor_cache)

    for relative, markers in REQUIRED_MARKERS.items():
        text = documents.get(relative, "")
        for marker in markers:
            checks += 1
            if marker not in text:
                errors.append(f"missing marker in {relative}: {marker}")

    index = documents.get("docs/README.md", "")
    for relative in REQUIRED_DOCS:
        if relative.startswith("docs/") and relative != "docs/README.md":
            checks += 1
            if f"]({Path(relative).name})" not in index and f"]({relative})" not in index:
                errors.append(f"document index does not link {relative}")

    command_classes, commands = extract_commands(ROOT)
    prototypes, startup_options = extract_startup_options(ROOT)
    cli_doc = documents.get("docs/命令行.md", "")
    checks += 1
    if len(command_classes) != 25 or len(commands) != 25:
        errors.append(f"unexpected interactive command count: {len(commands)}")
    for command in sorted(set(commands)):
        checks += 1
        if not re.search(rf"(?<![A-Za-z]){re.escape(command)}(?![A-Za-z])", cli_doc):
            errors.append(f"interactive command not documented: {command}")
    checks += 1
    if len(prototypes) != 21 or len(startup_options) != 21:
        errors.append(f"unexpected startup option count: {len(startup_options)}")
    for option in startup_options:
        checks += 1
        if f"--{option}" not in cli_doc:
            errors.append(f"startup option not documented: --{option}")

    build_doc = documents.get("docs/构建与发布.md", "")
    for script in BUILD_SCRIPTS:
        checks += 1
        if not (ROOT / script).is_file():
            errors.append(f"missing build script: {script}")
        if script not in build_doc:
            errors.append(f"build script not documented: {script}")

    english_path = args.original / "Modules/Readme.md"
    english_rows = parse_english_modules(english_path) if english_path.is_file() else []
    chinese_rows = parse_chinese_modules(ROOT / "Modules/Readme.md")
    checks += 1
    if len(english_rows) != 99:
        errors.append(f"expected 99 original module entries, found {len(english_rows)}")
    if len(chinese_rows) != 99:
        errors.append(f"expected 99 Chinese module entries, found {len(chinese_rows)}")
    english_by_id = {row["id"]: row for row in english_rows}
    chinese_by_id = {row["id"]: row for row in chinese_rows}
    if len(chinese_by_id) != len(chinese_rows):
        errors.append("duplicate module IDs in Chinese directory")
    for module_id in sorted(set(english_by_id) | set(chinese_by_id)):
        checks += 1
        original = english_by_id.get(module_id)
        localized = chinese_by_id.get(module_id)
        if original is None or localized is None:
            errors.append(f"module ID missing from one directory: {module_id}")
            continue
        for field in ("version", "author", "type"):
            if original[field] != localized[field]:
                errors.append(f"module {module_id} {field} changed: {original[field]} -> {localized[field]}")
        if not GUID.fullmatch(module_id):
            errors.append(f"invalid module ID: {module_id}")
        if not HAN.search(localized["description"]):
            errors.append(f"module description is not Chinese: {module_id}")
        if localized["description"] == original["description"]:
            errors.append(f"module description was not translated: {module_id}")
        module_dir = ROOT / "Modules" / module_id
        package = module_dir / f"{module_id}.v{localized['version']}.json.zip"
        if not module_dir.is_dir():
            errors.append(f"missing module directory: {module_id}")
        if not (module_dir / "Readme.pdf").is_file():
            errors.append(f"missing module manual: {module_id}/Readme.pdf")
        if not package.is_file():
            errors.append(f"missing module package: {module_id}.v{localized['version']}.json.zip")

    counts = collections.Counter(row["type"] for row in chinese_rows)
    for module_type, label in TYPE_LABELS.items():
        checks += 1
        if module_type not in documents.get("Modules/Readme.md", ""):
            errors.append(f"module type missing from Chinese directory: {module_type}")
        if label not in documents.get("Modules/Readme.md", ""):
            errors.append(f"Chinese module type label missing: {label}")
    for archive_name in ("modules.json.gz", "modules.tar.gz"):
        checks += 1
        if not (ROOT / "Modules" / archive_name).is_file():
            errors.append(f"missing module repository archive: {archive_name}")

    for relative, expected in LEGAL_HASHES.items():
        checks += 1
        path = ROOT / relative
        if not path.is_file():
            errors.append(f"missing legal file: {relative}")
            continue
        actual = sha256_file(path)
        if actual != expected:
            errors.append(f"legal file changed: {relative}: {actual}")
        if args.original.is_dir():
            original_path = args.original / relative
            if original_path.is_file() and sha256_file(original_path) != actual:
                errors.append(f"legal file differs from English original: {relative}")
        if HAN.search(read_utf8(path)):
            errors.append(f"legal/author metadata must remain original-language: {relative}")

    notice_requirements = {
        "NOTICE.txt": (
            "TreeViewer 2.2.0 Chinese Localization",
            "Original author: Giorgio Bianchini, University of Bristol",
            "Modification date: 2026-11-26",
            "AGPL-3.0-only",
            "complete corresponding source code",
            "do not endorse this modification",
        ),
        "THIRD-PARTY-NOTICES.txt": (
            "TreeViewer 2.2.0 Chinese Localization",
            "Third-Party",
            "GNU Affero General Public License",
        ),
    }
    for relative, markers in notice_requirements.items():
        checks += 1
        path = ROOT / relative
        if not path.is_file():
            errors.append(f"missing distribution notice: {relative}")
            continue
        text = read_utf8(path)
        for marker in markers:
            checks += 1
            if marker not in text:
                errors.append(f"distribution notice marker missing in {relative}: {marker}")

    for required_notice in ("NOTICE.txt", "THIRD-PARTY-NOTICES.txt"):
        checks += 1
        if required_notice not in REQUIRED_RELEASE_FILES:
            errors.append(f"release package does not require {required_notice}")

    for project in ("src/TreeViewer/TreeViewer.csproj", "src/TreeViewerCommandLine/TreeViewerCommandLine.csproj"):
        checks += 1
        project_text = read_utf8(ROOT / project)
        if "<PackageLicenseExpression>AGPL-3.0-only</PackageLicenseExpression>" not in project_text:
            errors.append(f"project license metadata is not AGPL-3.0-only: {project}")
        if "<Authors>Giorgio Bianchini</Authors>" not in project_text:
            errors.append(f"project author metadata changed: {project}")

    rtf_copies = sorted(path for path in iter_files(ROOT) if path.name == "Licence.rtf")
    source_rtf_copies = [path for path in rtf_copies if path.relative_to(ROOT).parts[0] != "Release"]
    checks += 1
    if len(source_rtf_copies) != 9:
        errors.append(f"expected 9 source/installer Licence.rtf copies, found {len(source_rtf_copies)}")
    for path in rtf_copies:
        checks += 1
        if sha256_file(path) != LEGAL_HASHES["Licence.rtf"]:
            errors.append(f"Licence.rtf copy differs: {path.relative_to(ROOT)}")

    citation = documents.get("docs/许可与引用.md", "")
    citation_source = read_utf8(ROOT / "CITATION.cff")
    citation_markers = {
        "Bianchini": 'family-names: "Bianchini"',
        "Giorgio": 'given-names: "Giorgio"',
        "Sánchez-Baracaldo": 'family-names: "Sánchez-Baracaldo"',
        "Patricia": 'given-names: "Patricia"',
        "0000-0003-0223-0339": "0000-0003-0223-0339",
        "0000-0002-5216-2664": "0000-0002-5216-2664",
        "2023-03-24": "2023-03-24",
    }
    for label, marker in citation_markers.items():
        checks += 1
        if marker not in citation_source:
            errors.append(f"CITATION.cff marker missing: {label}")
        if label not in citation and marker not in citation:
            errors.append(f"citation explanation missing: {label}")

    release = check_zip(ROOT, warnings, errors, args.strict_release)

    source_after = source_tree_digest(ROOT)
    checks += 1
    if source_before != source_after:
        warnings.append("src/** changed during verification, possibly by another process; rerun for a stable snapshot")
    if args.source_sha256 and source_after[0] != args.source_sha256:
        errors.append(f"src/** hash mismatch: expected {args.source_sha256}, got {source_after[0]}")

    report = {
        "passed": not errors,
        "checks": checks,
        "errors": errors,
        "warnings": warnings,
        "required_documents": len(documents),
        "interactive_commands": {"classes": len(command_classes), "commands": sorted(commands)},
        "startup_options": {"count": len(startup_options), "long_options": startup_options},
        "modules": {"count": len(chinese_rows), "types": dict(sorted(counts.items()))},
        "legal_files": LEGAL_HASHES,
        "distribution_notices": list(notice_requirements),
        "licence_rtf_copies": len(rtf_copies),
        "source_tree": {
            "sha256": source_after[0],
            "files": source_after[1],
            "bytes": source_after[2],
            "unchanged_during_check": source_before == source_after,
        },
        "release_zip": release,
    }

    if args.json:
        args.json.parent.mkdir(parents=True, exist_ok=True)
        args.json.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")

    print(f"Checked {checks} items across {len(documents)} documents")
    print(f"Commands: {len(commands)}; startup options: {len(startup_options)}; modules: {len(chinese_rows)}")
    print(f"Errors: {len(errors)}; warnings: {len(warnings)}")
    for error in errors[:60]:
        print(f"ERROR: {error}")
    if len(errors) > 60:
        print(f"... {len(errors) - 60} more errors")
    for warning in warnings:
        print(f"WARN: {warning}")
    print(f"Source tree SHA-256: {source_after[0]}")
    return 0 if not errors else 1


if __name__ == "__main__":
    sys.exit(main())
