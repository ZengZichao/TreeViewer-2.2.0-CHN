#!/usr/bin/env python3
"""只读验证 TreeViewer 2.2.0 中文 Windows Release/ZIP 与本地化源码。

默认检查 Release/Win-x64 和根目录 TreeViewer-2.2.0-zh-CN-win-x64.zip。
必需文件缺失在非严格模式下为警告，在 --strict 模式下为错误；ZIP 差异、
SHA-256 不一致、运行时配置异常和本地化资源不一致始终为错误。

本地化探针使用系统临时目录中的 .NET 8 控制台项目，只通过
Assembly.LoadFile 读取 ManifestResource，不枚举或执行业务类型。除 --json
明确指定的报告外，脚本不写仓库；探针项目、obj 和 bin 在结束后清理。
"""

import argparse
import hashlib
import importlib.util
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import zipfile
import zlib
from pathlib import Path

_PACKAGE_SPEC = importlib.util.spec_from_file_location(
    "treeviewer_package_release", Path(__file__).resolve().with_name("package-release.py")
)
if _PACKAGE_SPEC is None or _PACKAGE_SPEC.loader is None:
    raise RuntimeError("cannot load scripts/package-release.py")
_PACKAGE_RELEASE = importlib.util.module_from_spec(_PACKAGE_SPEC)
_PACKAGE_SPEC.loader.exec_module(_PACKAGE_RELEASE)
ARCHIVE_ROOT = _PACKAGE_RELEASE.ARCHIVE_ROOT
DEFAULT_ARCHIVE = "TreeViewer-2.2.0-zh-CN-win-x64.zip"
REQUIRED_FILES = tuple(_PACKAGE_RELEASE.REQUIRED_FILES)
LOCALIZATION_RESOURCES = (
    "TreeViewer.Assets.Localization.ui-core.json",
    "TreeViewer.Assets.Localization.ui-editor.json",
    "TreeViewer.Assets.Localization.ui-csharp.json",
    "TreeViewer.Assets.Localization.ui-modules.json",
    "TreeViewer.Assets.Localization.ui-xaml.json",
)
PROBE_MARKER = "TREEVIEWER_RELEASE_PROBE:"
PROBE_TIMEOUT_SECONDS = 180

PROBE_PROJECT = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <AssemblyName>TreeViewerReleaseResourceProbe</AssemblyName>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
    <UseSharedCompilation>false</UseSharedCompilation>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="Program.cs" />
  </ItemGroup>
</Project>
"""

PROBE_PROGRAM = r'''using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

internal static class Program
{
    private static readonly string[] ExpectedResources =
    {
        "TreeViewer.Assets.Localization.ui-core.json",
        "TreeViewer.Assets.Localization.ui-editor.json",
        "TreeViewer.Assets.Localization.ui-csharp.json",
        "TreeViewer.Assets.Localization.ui-modules.json",
        "TreeViewer.Assets.Localization.ui-xaml.json"
    };

    public static int Main(string[] args)
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Expected one TreeViewer.dll path argument.");
            return 2;
        }

        try
        {
            string assemblyPath = Path.GetFullPath(args[0]);
            Assembly assembly = Assembly.LoadFile(assemblyPath);
            HashSet<string> expected = new HashSet<string>(ExpectedResources, StringComparer.Ordinal);
            List<object> resources = new List<object>();

            // Deliberately do not call GetTypes(), GetExportedTypes(), or invoke application code.
            foreach (string name in assembly.GetManifestResourceNames().OrderBy(value => value, StringComparer.Ordinal))
            {
                if (!expected.Contains(name))
                {
                    continue;
                }

                using Stream stream = assembly.GetManifestResourceStream(name)
                    ?? throw new InvalidOperationException("ManifestResource stream is unavailable: " + name);
                using SHA256 sha256 = SHA256.Create();
                byte[] digest = sha256.ComputeHash(stream);
                resources.Add(new
                {
                    name,
                    size = stream.Length,
                    sha256 = Convert.ToHexString(digest).ToLowerInvariant()
                });
            }

            Console.WriteLine("TREEVIEWER_RELEASE_PROBE:" + JsonSerializer.Serialize(new
            {
                assembly = assemblyPath,
                resource_count = assembly.GetManifestResourceNames().Length,
                resources
            }));
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.ToString());
            return 1;
        }
    }
}
'''


class ReportFormatter(argparse.ArgumentDefaultsHelpFormatter, argparse.RawDescriptionHelpFormatter):
    """同时显示默认值和保留中文用法示例的换行。"""


def sha256_stream(stream):
    """以块方式计算二进制流的 SHA-256。"""
    digest = hashlib.sha256()
    for block in iter(lambda: stream.read(1024 * 1024), b""):
        digest.update(block)
    return digest.hexdigest()


def sha256_file(path):
    """计算文件 SHA-256，避免一次性读入大文件。"""
    with path.open("rb") as stream:
        return sha256_stream(stream)


def collect_release_files(release_dir):
    """收集 Release 中所有文件的相对路径，并保留目录遍历错误。"""
    files = {}
    errors = []
    if not release_dir.is_dir():
        return files, [f"Release 目录不存在: {release_dir}"]

    def on_error(error):
        errors.append(f"Release 目录遍历失败: {error}")

    for directory, directories, names in os.walk(release_dir, onerror=on_error):
        directories.sort()
        for name in sorted(names):
            path = Path(directory) / name
            try:
                if path.is_file():
                    files[path.relative_to(release_dir).as_posix()] = path
            except OSError as error:
                errors.append(f"无法检查 Release 文件 {path}: {error}")
    return files, errors


def archive_member_relative(name, is_directory):
    """校验 ZIP 成员路径，返回去除统一根前缀后的相对路径。"""
    if "\\" in name:
        return None, "ZIP 成员必须使用 / 作为路径分隔符"
    if name.startswith("/") or re.match(r"^[A-Za-z]:", name):
        return None, "ZIP 成员不能是绝对路径"
    prefix = ARCHIVE_ROOT + "/"
    if not name.startswith(prefix):
        return None, f"ZIP 成员必须位于 {ARCHIVE_ROOT}/ 下"
    relative = name[len(prefix):]
    if not relative:
        if is_directory and name == prefix:
            return "", None
        return None, "ZIP 根目录项必须以 / 结尾"
    if is_directory and relative.endswith("/"):
        relative = relative[:-1]
    if not relative:
        return None, "ZIP 目录成员路径无效"
    parts = relative.split("/")
    if any(part in {"", ".", ".."} for part in parts):
        return None, "ZIP 成员包含空路径段、. 或 .."
    return relative, None


def inspect_archive(archive_path):
    """检查 ZIP 可读性、CRC、根前缀和重复项，不提取任何文件。"""
    state = {
        "path": str(archive_path),
        "available": False,
        "open_error": None,
        "member_count": 0,
        "file_count": 0,
        "crc_checked": False,
        "crc_bad_member": None,
        "crc_error": None,
        "archive_root": ARCHIVE_ROOT,
        "invalid_entries": [],
        "duplicate_entries": [],
        "files": set(),
    }
    if not archive_path.is_file():
        state["open_error"] = f"ZIP 文件不存在: {archive_path}"
        return state

    try:
        with zipfile.ZipFile(archive_path) as archive:
            state["available"] = True
            members = archive.infolist()
            state["member_count"] = len(members)
            state["crc_checked"] = True
            try:
                state["crc_bad_member"] = archive.testzip()
            except (OSError, RuntimeError, NotImplementedError, ValueError, EOFError, zlib.error, zipfile.BadZipFile) as error:
                state["crc_error"] = f"ZIP CRC 校验异常: {error}"

            seen = {}
            for member in members:
                relative, error = archive_member_relative(member.filename, member.is_dir())
                if error:
                    state["invalid_entries"].append({"entry": member.filename, "error": error})
                    continue
                if member.is_dir():
                    continue
                if relative in seen:
                    state["duplicate_entries"].append({
                        "path": relative,
                        "entries": [seen[relative], member.filename],
                    })
                    continue
                seen[relative] = member.filename
                state["files"].add(relative)
            state["file_count"] = len(state["files"])
    except (OSError, RuntimeError, NotImplementedError, ValueError, EOFError, zlib.error, zipfile.BadZipFile) as error:
        state["open_error"] = f"无法打开 ZIP: {error}"
    return state


def compare_release_and_zip(release_dir, release_files, archive_path, archive_state):
    """核对每个共有 Release 文件的 SHA-256，并报告双方独有文件。"""
    result = {
        "release_only": [],
        "zip_only": [],
        "hash_mismatches": [],
        "read_errors": [],
        "compared_files": 0,
        "matched_files": 0,
        "error": None,
    }
    if not release_dir.is_dir():
        result["error"] = "Release 目录不可用，无法核对文件"
        return result
    if not archive_state["available"]:
        result["error"] = archive_state["open_error"] or "ZIP 不可用，无法核对文件"
        return result

    zip_files = archive_state["files"]
    result["release_only"] = sorted(set(release_files) - zip_files)
    result["zip_only"] = sorted(zip_files - set(release_files))
    common = sorted(set(release_files) & zip_files)
    try:
        with zipfile.ZipFile(archive_path) as archive:
            members = {member.filename: member for member in archive.infolist() if not member.is_dir()}
            for relative in common:
                member_name = f"{ARCHIVE_ROOT}/{relative}"
                member = members.get(member_name)
                if member is None:
                    result["read_errors"].append({"path": relative, "error": "ZIP 成员不存在"})
                    continue
                try:
                    release_hash = sha256_file(release_files[relative])
                    with archive.open(member) as stream:
                        zip_hash = sha256_stream(stream)
                except (OSError, RuntimeError, NotImplementedError, ValueError, EOFError, zlib.error, zipfile.BadZipFile) as error:
                    result["read_errors"].append({"path": relative, "error": str(error)})
                    continue
                result["compared_files"] += 1
                if release_hash == zip_hash:
                    result["matched_files"] += 1
                else:
                    result["hash_mismatches"].append({
                        "path": relative,
                        "release_sha256": release_hash,
                        "zip_sha256": zip_hash,
                    })
    except (OSError, RuntimeError, NotImplementedError, ValueError, EOFError, zlib.error, zipfile.BadZipFile) as error:
        result["error"] = f"重新打开 ZIP 失败: {error}"
    return result


def read_json_file(path, label):
    """读取 UTF-8 JSON；返回数据和面向用户的中文错误。"""
    try:
        return json.loads(path.read_text(encoding="utf-8-sig")), None
    except (OSError, UnicodeError, ValueError) as error:
        return None, f"{label} 读取失败 ({path}): {error}"


def check_runtime_config(release_dir):
    """验证 net7.0 self-contained runtimeconfig 及运行时标志文件。"""
    path = release_dir / "TreeViewer.runtimeconfig.json"
    result = {
        "path": str(path),
        "tfm": None,
        "self_contained": False,
        "framework": None,
        "included_frameworks": [],
        "core_framework_version": None,
        "core_runtime_files": {},
        "errors": [],
        "warnings": [],
    }
    data, error = read_json_file(path, "TreeViewer.runtimeconfig.json")
    if error:
        result["errors"].append(error)
        return result
    if not isinstance(data, dict):
        result["errors"].append("TreeViewer.runtimeconfig.json 顶层必须是对象")
        return result
    options = data.get("runtimeOptions")
    if not isinstance(options, dict):
        result["errors"].append("TreeViewer.runtimeconfig.json 缺少 runtimeOptions 对象")
        return result

    result["tfm"] = options.get("tfm")
    result["framework"] = options.get("framework")
    included = options.get("includedFrameworks")
    result["self_contained"] = isinstance(included, list) and bool(included)
    if result["self_contained"]:
        result["included_frameworks"] = included

    if result["tfm"] != "net7.0":
        result["errors"].append(f"runtimeconfig tfm 应为 net7.0，实际为 {result['tfm']!r}")
    if options.get("framework") is not None:
        result["errors"].append("self-contained runtimeconfig 不应同时包含 framework")
    if not result["self_contained"]:
        result["errors"].append("runtimeconfig 缺少非空 includedFrameworks，不是预期的 self-contained 配置")
    else:
        for index, framework in enumerate(included):
            if (
                not isinstance(framework, dict)
                or not isinstance(framework.get("name"), str)
                or not isinstance(framework.get("version"), str)
                or not framework["name"].strip()
                or not framework["version"].strip()
            ):
                result["errors"].append(f"includedFrameworks[{index}] 必须包含非空字符串 name 和 version")
                continue
            if framework["name"] == "Microsoft.NETCore.App":
                if result["core_framework_version"] is not None:
                    result["errors"].append("includedFrameworks 重复包含 Microsoft.NETCore.App")
                result["core_framework_version"] = framework["version"]
        if result["core_framework_version"] is None:
            result["errors"].append("includedFrameworks 缺少 Microsoft.NETCore.App")
        elif not re.fullmatch(r"7\.\d+\.\d+(?:[-+][0-9A-Za-z.-]+)?", result["core_framework_version"]):
            result["errors"].append(f"Microsoft.NETCore.App 版本与 net7.0 不一致: {result['core_framework_version']}")

    for name in ("System.Private.CoreLib.dll", "hostfxr.dll", "hostpolicy.dll"):
        present = (release_dir / name).is_file()
        result["core_runtime_files"][name] = present
    missing_markers = [name for name, present in result["core_runtime_files"].items() if not present]
    if missing_markers:
        result["warnings"].append("自包含运行时标志文件缺失: " + ", ".join(missing_markers))
    return result


def check_deps_config(release_dir, runtimeconfig):
    """验证 deps.json 的 win-x64 runtimeTarget、runtimepack 和主程序登记。"""
    path = release_dir / "TreeViewer.deps.json"
    expected_target = ".NETCoreApp,Version=v7.0/win-x64"
    expected_pack = "runtimepack.Microsoft.NETCore.App.Runtime.win-x64"
    result = {
        "path": str(path),
        "runtime_target": None,
        "runtime_packs": [],
        "treeviewer_runtime_registered": False,
        "errors": [],
    }
    data, error = read_json_file(path, "TreeViewer.deps.json")
    if error:
        result["errors"].append(error)
        return result
    if not isinstance(data, dict):
        result["errors"].append("TreeViewer.deps.json 顶层必须是对象")
        return result

    runtime_target = data.get("runtimeTarget")
    if not isinstance(runtime_target, dict):
        result["errors"].append("TreeViewer.deps.json 缺少 runtimeTarget 对象")
        return result
    result["runtime_target"] = runtime_target.get("name")
    if result["runtime_target"] != expected_target:
        result["errors"].append(f"deps runtimeTarget 应为 {expected_target}，实际为 {result['runtime_target']!r}")

    libraries = data.get("libraries")
    if isinstance(libraries, dict):
        for key in libraries:
            name, separator, version = key.partition("/")
            if separator and name == expected_pack:
                result["runtime_packs"].append(version)
    else:
        result["errors"].append("TreeViewer.deps.json 缺少 libraries 对象")
    if not result["runtime_packs"]:
        result["errors"].append(f"deps.json 未登记 {expected_pack}，不像 self-contained 发布")
    elif len(set(result["runtime_packs"])) > 1:
        result["errors"].append("deps.json 包含多个不同版本的 .NET 7 win-x64 runtimepack")

    targets = data.get("targets")
    target = targets.get(expected_target) if isinstance(targets, dict) else None
    if not isinstance(target, dict):
        result["errors"].append(f"deps.json 缺少 targets[{expected_target!r}] 对象")
    else:
        treeviewer = next((value for key, value in target.items() if isinstance(key, str) and key.startswith("TreeViewer/")), None)
        runtime = treeviewer.get("runtime") if isinstance(treeviewer, dict) else None
        result["treeviewer_runtime_registered"] = isinstance(runtime, dict) and "TreeViewer.dll" in runtime
        if not result["treeviewer_runtime_registered"]:
            result["errors"].append("deps.json 的 TreeViewer 目标未登记 runtime/TreeViewer.dll")

    expected_version = runtimeconfig.get("core_framework_version")
    if expected_version and result["runtime_packs"] and expected_version not in result["runtime_packs"]:
        result["errors"].append(
            f"runtimeconfig Microsoft.NETCore.App {expected_version} 与 deps runtimepack {result['runtime_packs']} 不一致"
        )
    return result


def hash_localization_sources(root):
    """计算五个本地化源文件的原始字节 SHA-256。"""
    source_dir = root / "src/TreeViewer/Assets/Localization"
    hashes = {}
    errors = []
    for name in LOCALIZATION_RESOURCES:
        filename = name[len("TreeViewer.Assets.Localization."):]
        path = source_dir / filename
        try:
            hashes[filename] = {"path": str(path), "sha256": sha256_file(path)}
        except OSError as error:
            errors.append(f"本地化源文件不可读 ({path}): {error}")
    return hashes, errors


def truncated_output(value, limit=12000):
    """限制探针诊断输出，保留最有助于定位错误的尾部。"""
    if value is None:
        return ""
    if isinstance(value, bytes):
        value = value.decode("utf-8", errors="replace")
    text = str(value)
    return text[-limit:]


def run_resource_probe(assembly_path):
    """在系统临时目录构建并运行 .NET 8 ManifestResource 探针。"""
    probe = {
        "ran": False,
        "succeeded": False,
        "dotnet": None,
        "assembly": str(assembly_path),
        "temporary_directory": None,
        "temporary_directory_cleaned": False,
        "returncode": None,
        "manifest_resource_count": None,
        "resources": [],
        "stdout": "",
        "stderr": "",
        "error_code": None,
        "error": None,
    }
    dotnet = shutil.which("dotnet")
    if not dotnet:
        probe["error_code"] = "dotnet_missing"
        probe["error"] = "PATH 中未找到 dotnet；无法运行 .NET 8 ManifestResource 探针"
        return probe
    probe["dotnet"] = str(Path(dotnet).resolve())

    if not assembly_path.is_file():
        probe["error_code"] = "missing_assembly"
        probe["error"] = f"TreeViewer.dll 不存在，ManifestResource 探针未运行: {assembly_path}"
        return probe

    try:
        with tempfile.TemporaryDirectory(prefix="treeviewer-release-probe-") as temporary:
            temporary_path = Path(temporary)
            probe["temporary_directory"] = str(temporary_path)
            project_path = temporary_path / "ReleaseResourceProbe.csproj"
            program_path = temporary_path / "Program.cs"
            project_path.write_text(PROBE_PROJECT, encoding="utf-8")
            program_path.write_text(PROBE_PROGRAM, encoding="utf-8")
            environment = os.environ.copy()
            environment.update({
                "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
                "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
                "DOTNET_NOLOGO": "1",
                "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE": "true",
                "DOTNET_CLI_USE_MSBUILD_SERVER": "0",
                "DOTNET_CLI_HOME": str(temporary_path / ".dotnet"),
                "NUGET_PACKAGES": str(temporary_path / ".nuget/packages"),
                "MSBUILDDISABLENODEREUSE": "1",
            })
            command = [
                probe["dotnet"],
                "run",
                "--project", str(project_path),
                "--configuration", "Release",
                "--", str(assembly_path.resolve()),
            ]
            probe["ran"] = True
            try:
                completed = subprocess.run(
                    command,
                    cwd=temporary_path,
                    env=environment,
                    capture_output=True,
                    text=True,
                    encoding="utf-8",
                    errors="replace",
                    timeout=PROBE_TIMEOUT_SECONDS,
                    check=False,
                )
            except subprocess.TimeoutExpired as error:
                probe["error_code"] = "probe_timeout"
                probe["error"] = f"ManifestResource 探针超时 ({PROBE_TIMEOUT_SECONDS} 秒)"
                probe["stdout"] = truncated_output(error.stdout)
                probe["stderr"] = truncated_output(error.stderr)
                return probe
            except OSError as error:
                probe["error_code"] = "probe_launch_failed"
                probe["error"] = f"无法启动 dotnet 探针: {error}"
                return probe

            probe["returncode"] = completed.returncode
            probe["stdout"] = truncated_output(completed.stdout)
            probe["stderr"] = truncated_output(completed.stderr)
            marker_line = next(
                (line for line in completed.stdout.splitlines() if line.startswith(PROBE_MARKER)),
                None,
            )
            if completed.returncode != 0:
                probe["error_code"] = "probe_failed"
                probe["error"] = f"dotnet 探针退出码为 {completed.returncode}"
                return probe
            if marker_line is None:
                probe["error_code"] = "probe_output_invalid"
                probe["error"] = "dotnet 探针未返回预期的 ManifestResource JSON 标记"
                return probe
            try:
                payload = json.loads(marker_line[len(PROBE_MARKER):])
            except ValueError as error:
                probe["error_code"] = "probe_output_invalid"
                probe["error"] = f"ManifestResource 探针 JSON 解析失败: {error}"
                return probe
            if not isinstance(payload, dict) or not isinstance(payload.get("resources"), list):
                probe["error_code"] = "probe_output_invalid"
                probe["error"] = "ManifestResource 探针 JSON 结构无效"
                return probe
            probe["succeeded"] = True
            probe["manifest_resource_count"] = payload.get("resource_count")
            probe["resources"] = payload["resources"]
    except (OSError, UnicodeError) as error:
        probe["succeeded"] = False
        probe["error_code"] = "probe_failed"
        probe["error"] = f"ManifestResource 探针失败或临时目录清理失败: {error}"
    finally:
        recorded_temporary = probe["temporary_directory"]
        probe["temporary_directory_cleaned"] = (
            recorded_temporary is not None and not Path(recorded_temporary).exists()
        )
    return probe


def add_check(report, check_id, title, status, message, strict, details=None):
    """添加阶段结果；严格模式将所有警告提升为错误。"""
    if strict and status == "WARN":
        status = "FAIL"
        message = "严格模式: " + message
    check = {"id": check_id, "title": title, "status": status, "message": message}
    if details is not None:
        check["details"] = details
    report["checks"].append(check)


def finalize_report(report):
    """根据阶段结果计算总体状态和摘要。"""
    counts = {status: 0 for status in ("PASS", "FAIL", "WARN")}
    for check in report["checks"]:
        counts[check["status"]] += 1
    report["summary"] = {
        "pass": counts["PASS"],
        "fail": counts["FAIL"],
        "warn": counts["WARN"],
        "release_files": report["release"]["file_count"],
        "zip_files": report["archive"]["file_count"],
        "compared_files": report["archive"]["compared_files"],
        "matched_files": report["archive"]["matched_files"],
        "localization_resources_matched": report["localization"]["matched_resources"],
    }
    report["passed"] = counts["FAIL"] == 0
    return report


def print_report(report):
    """输出适合终端阅读的 PASS/FAIL/WARN 阶段结果和摘要。"""
    print("TreeViewer 2.2.0 中文 Windows Release/ZIP 验证")
    print(f"根目录: {report['paths']['root']}")
    print(f"Release: {report['paths']['release_dir']}")
    print(f"ZIP: {report['paths']['archive']}")
    for check in report["checks"]:
        print(f"{check['status']} {check['title']}: {check['message']}")
        details = check.get("details", {})
        if check["id"] == "release_zip_hashes":
            for key, label in (("release_only", "Release 独有"), ("zip_only", "ZIP 独有")):
                paths = details.get(key, [])
                for path in paths[:20]:
                    print(f"    {label}: {path}")
                if len(paths) > 20:
                    print(f"    ... 另有 {len(paths) - 20} 个{label}文件；使用 --json 查看完整列表")
            mismatches = details.get("hash_mismatches", [])
            for mismatch in mismatches[:20]:
                print(f"    SHA-256 不一致: {mismatch['path']}")
            if len(mismatches) > 20:
                print(f"    ... 另有 {len(mismatches) - 20} 个 SHA-256 不一致文件；使用 --json 查看完整列表")
        elif check["id"] == "localization_resources":
            for resource in details.get("resources", []):
                if resource["status"] == "FAIL":
                    print(
                        f"    资源失败: {resource['resource']}; "
                        f"源码={resource.get('source_sha256')}; "
                        f"程序集={resource.get('embedded_sha256')}"
                    )
    summary = report["summary"]
    result = "PASS" if report["passed"] else "FAIL"
    print(
        f"结果: {result}; PASS={summary['pass']}, FAIL={summary['fail']}, WARN={summary['warn']}; "
        f"Release/ZIP 文件={summary['release_files']}/{summary['zip_files']}, "
        f"SHA-256 一致={summary['matched_files']}/{summary['compared_files']}, "
        f"本地化资源一致={summary['localization_resources_matched']}/{len(LOCALIZATION_RESOURCES)}"
    )


def main():
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="backslashreplace")
    parser = argparse.ArgumentParser(
        description="只读验证 Windows Release/ZIP、self-contained 配置及 TreeViewer.dll 本地化资源。",
        epilog=(
            "示例:\n"
            "  python scripts/verify-release.py\n"
            "  python scripts/verify-release.py --strict\n"
            "  python scripts/verify-release.py --json release-verification.json\n\n"
            "相对 --release-dir/--archive 按 --root 解析；相对 --json 按当前工作目录解析。\n"
            "退出码 0 表示通过（非严格模式允许警告），1 表示失败。"
        ),
        formatter_class=ReportFormatter,
    )
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parent.parent, help="仓库根目录")
    parser.add_argument("--release-dir", type=Path, default=Path("Release/Win-x64"), help="Release 目录；相对路径按仓库根目录解析")
    parser.add_argument("--archive", type=Path, default=Path(DEFAULT_ARCHIVE), help="ZIP 路径；相对路径按仓库根目录解析")
    parser.add_argument("--json", type=Path, help="写入指定 JSON 报告；不指定时不写仓库文件")
    parser.add_argument("--strict", action="store_true", help="严格模式：将所有警告（包括必需文件缺失）视为错误")
    args = parser.parse_args()

    root = args.root.expanduser().resolve()
    release_dir = args.release_dir.expanduser()
    release_dir = (release_dir if release_dir.is_absolute() else root / release_dir).resolve()
    archive_path = args.archive.expanduser()
    archive_path = (archive_path if archive_path.is_absolute() else root / archive_path).resolve()
    json_path = args.json.expanduser() if args.json else None
    source_dir = root / "src/TreeViewer/Assets/Localization"

    report = {
        "schema_version": 1,
        "tool": "scripts/verify-release.py",
        "strict": args.strict,
        "passed": False,
        "paths": {
            "root": str(root),
            "release_dir": str(release_dir),
            "archive": str(archive_path),
            "localization_source_dir": str(source_dir),
        },
        "release": {
            "file_count": 0,
            "required_files": list(REQUIRED_FILES),
            "missing_in_release": [],
            "missing_in_zip": [],
            "scan_errors": [],
        },
        "archive": {
            "file_count": 0,
            "member_count": 0,
            "crc_checked": False,
            "crc_bad_member": None,
            "crc_error": None,
            "archive_root": ARCHIVE_ROOT,
            "invalid_entries": [],
            "duplicate_entries": [],
            "release_only": [],
            "zip_only": [],
            "hash_mismatches": [],
            "read_errors": [],
            "compared_files": 0,
            "matched_files": 0,
            "open_error": None,
            "comparison_error": None,
        },
        "runtime": {"runtimeconfig": {}, "deps": {}},
        "probe": {},
        "localization": {
            "source_dir": str(source_dir),
            "source_errors": [],
            "resources": [],
            "matched_resources": 0,
        },
        "json_report": None,
        "checks": [],
        "summary": {},
    }

    release_files, scan_errors = collect_release_files(release_dir)
    report["release"]["file_count"] = len(release_files)
    report["release"]["scan_errors"] = scan_errors
    archive_state = inspect_archive(archive_path)
    comparison = compare_release_and_zip(release_dir, release_files, archive_path, archive_state)
    for key in ("member_count", "file_count", "crc_checked", "crc_bad_member", "crc_error", "invalid_entries", "duplicate_entries", "release_only", "zip_only", "hash_mismatches", "read_errors", "compared_files", "matched_files"):
        report["archive"][key] = archive_state[key] if key in archive_state else comparison[key]
    report["archive"]["open_error"] = archive_state["open_error"]
    report["archive"]["comparison_error"] = comparison["error"]

    missing_release = [name for name in REQUIRED_FILES if name not in release_files]
    missing_zip = [name for name in REQUIRED_FILES if name not in archive_state["files"]]
    report["release"]["missing_in_release"] = missing_release
    report["release"]["missing_in_zip"] = missing_zip
    missing_messages = []
    if missing_release:
        missing_messages.append("Release 缺失: " + ", ".join(missing_release))
    if missing_zip:
        missing_messages.append("ZIP 缺失: " + ", ".join(missing_zip))
    if missing_messages:
        add_check(
            report, "required_files", "必需文件", "WARN", "；".join(missing_messages), args.strict,
            {"required_files": list(REQUIRED_FILES), "missing_in_release": missing_release, "missing_in_zip": missing_zip},
        )
    else:
        add_check(report, "required_files", "必需文件", "PASS", f"Release 与 ZIP 均包含全部 {len(REQUIRED_FILES)} 个必需文件", args.strict)

    if scan_errors:
        add_check(report, "release_scan", "Release 文件扫描", "FAIL", "；".join(scan_errors), args.strict, {"errors": scan_errors})
    else:
        add_check(report, "release_scan", "Release 文件扫描", "PASS", f"读取到 {len(release_files)} 个文件", args.strict)

    if not archive_state["available"]:
        add_check(report, "archive_crc", "ZIP CRC", "FAIL", archive_state["open_error"], args.strict)
        add_check(report, "archive_layout", "ZIP 根前缀", "FAIL", "ZIP 不可用，无法检查根前缀", args.strict)
    else:
        if archive_state["crc_error"]:
            crc_message = archive_state["crc_error"]
            crc_status = "FAIL"
        elif archive_state["crc_bad_member"]:
            crc_message = f"CRC 校验失败: {archive_state['crc_bad_member']}"
            crc_status = "FAIL"
        else:
            crc_message = f"{archive_state['member_count']} 个 ZIP 成员 CRC 校验通过"
            crc_status = "PASS"
        add_check(report, "archive_crc", "ZIP CRC", crc_status, crc_message, args.strict)

        layout_errors = []
        if archive_state["invalid_entries"]:
            layout_errors.append(f"{len(archive_state['invalid_entries'])} 个成员路径不符合统一根前缀")
        if archive_state["duplicate_entries"]:
            layout_errors.append(f"{len(archive_state['duplicate_entries'])} 个重复文件路径")
        if layout_errors:
            add_check(
                report, "archive_layout", "ZIP 根前缀", "FAIL", "；".join(layout_errors), args.strict,
                {"archive_root": ARCHIVE_ROOT, "invalid_entries": archive_state["invalid_entries"], "duplicate_entries": archive_state["duplicate_entries"]},
            )
        else:
            add_check(report, "archive_layout", "ZIP 根前缀", "PASS", f"所有成员均位于 {ARCHIVE_ROOT}/ 下，且无重复文件路径", args.strict)

    comparison_errors = []
    if comparison["error"]:
        comparison_errors.append(comparison["error"])
    if comparison["release_only"]:
        comparison_errors.append(f"Release 独有 {len(comparison['release_only'])} 个文件")
    if comparison["zip_only"]:
        comparison_errors.append(f"ZIP 独有 {len(comparison['zip_only'])} 个文件")
    if comparison["hash_mismatches"]:
        comparison_errors.append(f"SHA-256 不一致 {len(comparison['hash_mismatches'])} 个文件")
    if comparison["read_errors"]:
        comparison_errors.append(f"文件读取错误 {len(comparison['read_errors'])} 个")
    comparison_message = (
        "；".join(comparison_errors) if comparison_errors else
        f"SHA-256 一致 {comparison['matched_files']}/{comparison['compared_files']}；Release 独有 0；ZIP 独有 0"
    )
    add_check(
        report, "release_zip_hashes", "Release/ZIP 文件一致性", "FAIL" if comparison_errors else "PASS",
        comparison_message, args.strict,
        {
            "release_only": comparison["release_only"],
            "zip_only": comparison["zip_only"],
            "hash_mismatches": comparison["hash_mismatches"],
            "read_errors": comparison["read_errors"],
            "compared_files": comparison["compared_files"],
            "matched_files": comparison["matched_files"],
        },
    )

    runtimeconfig = check_runtime_config(release_dir)
    deps = check_deps_config(release_dir, runtimeconfig)
    report["runtime"]["runtimeconfig"] = runtimeconfig
    report["runtime"]["deps"] = deps
    runtime_errors = runtimeconfig["errors"]
    runtime_warnings = runtimeconfig["warnings"]
    runtime_status = "FAIL" if runtime_errors else ("WARN" if runtime_warnings else "PASS")
    runtime_message = "；".join(runtime_errors + runtime_warnings) or (
        f"tfm=net7.0；self-contained；Microsoft.NETCore.App {runtimeconfig['core_framework_version']}"
    )
    add_check(report, "runtimeconfig", "运行时配置", runtime_status, runtime_message, args.strict, runtimeconfig)
    deps_status = "FAIL" if deps["errors"] else "PASS"
    deps_message = "；".join(deps["errors"]) or (
        f"runtimeTarget={deps['runtime_target']}；runtimepack={', '.join(deps['runtime_packs'])}；TreeViewer.dll 已登记"
    )
    add_check(report, "deps", "self-contained deps", deps_status, deps_message, args.strict, deps)

    source_hashes, source_errors = hash_localization_sources(root)
    report["localization"]["source_errors"] = source_errors
    if source_errors:
        add_check(report, "localization_sources", "本地化源文件", "FAIL", "；".join(source_errors), args.strict, {"errors": source_errors})
    else:
        add_check(report, "localization_sources", "本地化源文件", "PASS", f"读取到 {len(source_hashes)} 个源文件并计算 SHA-256", args.strict, {"sha256": source_hashes})

    probe = run_resource_probe(release_dir / "TreeViewer.dll")
    report["probe"] = probe
    if probe["succeeded"]:
        add_check(
            report, "manifest_probe", "ManifestResource 探针", "PASS",
            f".NET 8 探针读取到 {probe['manifest_resource_count']} 个清单资源；临时目录已清理", args.strict,
            {key: value for key, value in probe.items() if key not in {"resources"}},
        )
    elif probe["error_code"] == "missing_assembly":
        add_check(report, "manifest_probe", "ManifestResource 探针", "WARN", probe["error"], args.strict, probe)
    else:
        add_check(report, "manifest_probe", "ManifestResource 探针", "FAIL", probe["error"], args.strict, probe)

    resource_rows = []
    resource_errors = []
    embedded = {}
    if probe["succeeded"]:
        for resource in probe["resources"]:
            if not isinstance(resource, dict) or not isinstance(resource.get("name"), str):
                resource_errors.append("探针返回了无效的资源记录")
                continue
            name = resource["name"]
            if name in embedded:
                resource_errors.append(f"探针重复返回资源: {name}")
            embedded[name] = resource

    for resource_name in LOCALIZATION_RESOURCES:
        filename = resource_name[len("TreeViewer.Assets.Localization."):]
        source = source_hashes.get(filename)
        manifest = embedded.get(resource_name)
        source_hash = source["sha256"] if source else None
        embedded_hash = manifest.get("sha256") if isinstance(manifest, dict) else None
        if not probe["succeeded"]:
            status = "FAIL" if not source else "NOT_CHECKED"
        elif not source:
            status = "FAIL"
            resource_errors.append(f"本地化源文件缺失: {filename}")
        elif not isinstance(manifest, dict):
            status = "FAIL"
            resource_errors.append(f"ManifestResource 缺失: {resource_name}")
        elif not isinstance(embedded_hash, str) or not re.fullmatch(r"[0-9a-f]{64}", embedded_hash):
            status = "FAIL"
            resource_errors.append(f"ManifestResource SHA-256 无效: {resource_name}")
        elif source_hash != embedded_hash:
            status = "FAIL"
            resource_errors.append(f"ManifestResource 与源文件 SHA-256 不一致: {resource_name}")
        else:
            status = "PASS"
        if status == "PASS":
            report["localization"]["matched_resources"] += 1
        resource_rows.append({
            "resource": resource_name,
            "source": filename,
            "source_sha256": source_hash,
            "embedded_sha256": embedded_hash,
            "embedded_size": manifest.get("size") if isinstance(manifest, dict) else None,
            "status": status,
        })
    report["localization"]["resources"] = resource_rows

    if source_errors:
        localization_status = "FAIL"
        localization_message = "本地化源文件不可读，无法完成字节一致性验证"
    elif not probe["succeeded"]:
        localization_status = "WARN"
        localization_message = "ManifestResource 探针未成功，五个资源字节比对未运行"
    elif resource_errors:
        localization_status = "FAIL"
        localization_message = "；".join(resource_errors)
    else:
        localization_status = "PASS"
        localization_message = f"五个 ManifestResource 均存在，原始字节 SHA-256 与源文件完全一致 ({report['localization']['matched_resources']}/5)"
    add_check(
        report, "localization_resources", "本地化资源字节一致性", localization_status,
        localization_message, args.strict, {"resources": resource_rows, "errors": resource_errors},
    )

    finalize_report(report)
    if json_path:
        report["json_report"] = {"path": str(json_path.resolve()), "written": True}
        try:
            json_path.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        except OSError as error:
            report["json_report"]["written"] = False
            add_check(report, "json_report", "JSON 报告", "FAIL", f"无法写入 {json_path}: {error}", args.strict)

    finalize_report(report)
    print_report(report)
    return 0 if report["passed"] else 1


if __name__ == "__main__":
    sys.exit(main())
