#!/usr/bin/env python3
"""Package the macOS and Linux self-contained release directories."""

import argparse
import gzip
import hashlib
import shutil
import stat
import struct
import sys
import tarfile
import zipfile
from pathlib import Path

EPOCH = 1795622400
MAC_REQUIRED = (
    "TreeViewer.app/Contents/Info.plist",
    "TreeViewer.app/Contents/MacOS/TreeViewer",
    "TreeViewer.app/Contents/MacOS/TreeViewerCommandLine",
    "TreeViewer.app/Contents/MacOS/TreeViewer.dll",
    "TreeViewer.app/Contents/Resources/LICENSE",
    "TreeViewer.app/Contents/Resources/Licence.rtf",
    "TreeViewer.app/Contents/Resources/NOTICE.txt",
    "TreeViewer.app/Contents/Resources/THIRD-PARTY-NOTICES.txt",
    "TreeViewer.app/Contents/Resources/CITATION.cff",
    "TreeViewer.app/Contents/Resources/Fonts/LICENSE.txt",
)
LINUX_REQUIRED = (
    "TreeViewer",
    "TreeViewerCommandLine",
    "TreeViewer.dll",
    "LICENSE",
    "Licence.rtf",
    "NOTICE.txt",
    "THIRD-PARTY-NOTICES.txt",
    "CITATION.cff",
    "Fonts/LICENSE.txt",
)
LINUX_EXECUTABLES = {"TreeViewer", "TreeViewerCommandLine", "DebuggerClient", "createdump"}


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def source_files(source, required):
    files = sorted(path for path in source.rglob("*") if path.is_file())
    names = {path.relative_to(source).as_posix() for path in files}
    missing = sorted(set(required) - names)
    if missing:
        raise RuntimeError(f"Missing required files in {source}: {', '.join(missing)}")
    symbols = [path.relative_to(source).as_posix() for path in files if path.suffix.lower() == ".pdb"]
    if symbols:
        raise RuntimeError(f"PDB files are not allowed: {', '.join(symbols)}")
    return files


def package_macos(root, output_dir, platform, architecture):
    source = root / "Release" / platform
    prefix = f"TreeViewer-2.2.0-zh-CN-mac-{architecture}"
    output = output_dir / f"{prefix}.zip"
    temporary = output.with_suffix(".zip.tmp")
    files = source_files(source, MAC_REQUIRED)
    expected_cputype = 0x0100000C if architecture == "arm64" else 0x01000007
    apphost = source / "TreeViewer.app/Contents/MacOS/TreeViewer"
    with apphost.open("rb") as stream:
        header = stream.read(8)
    if len(header) != 8 or header[:4] != b"\xcf\xfa\xed\xfe" or struct.unpack("<I", header[4:])[0] != expected_cputype:
        raise RuntimeError(f"Unexpected macOS executable architecture: {apphost}")

    with zipfile.ZipFile(temporary, "w", compression=zipfile.ZIP_DEFLATED, compresslevel=6) as archive:
        for path in files:
            relative = path.relative_to(source).as_posix()
            info = zipfile.ZipInfo(f"{prefix}/{relative}", date_time=(2026, 11, 26, 0, 0, 0))
            info.compress_type = zipfile.ZIP_DEFLATED
            executable = path.parent.name == "MacOS" and path.suffix == ""
            info.external_attr = (0o100755 if executable else 0o100644) << 16
            archive.writestr(info, path.read_bytes())

    with zipfile.ZipFile(temporary) as archive:
        bad_member = archive.testzip()
        if bad_member is not None:
            raise RuntimeError(f"CRC verification failed: {bad_member}")
        names = set(archive.namelist())
        roots = {name.split("/", 1)[0] for name in names}
        if roots != {prefix}:
            raise RuntimeError(f"Unexpected ZIP roots: {sorted(roots)}")
        for name in MAC_REQUIRED:
            member = f"{prefix}/{name}"
            if member not in names:
                raise RuntimeError(f"Missing archive member: {member}")
        for name in ("TreeViewer", "TreeViewerCommandLine"):
            member = archive.getinfo(f"{prefix}/TreeViewer.app/Contents/MacOS/{name}")
            if not (member.external_attr >> 16) & stat.S_IXUSR:
                raise RuntimeError(f"Executable bit missing: {member.filename}")
    temporary.replace(output)
    print(f"{output.name}\t{output.stat().st_size}\t{sha256(output)}")


def package_linux(root, output_dir):
    source = root / "Release/Linux-x64"
    prefix = "TreeViewer-2.2.0-zh-CN-linux-x64"
    output = output_dir / f"{prefix}.tar.gz"
    temporary = output.with_suffix(".tar.gz.tmp")
    files = source_files(source, LINUX_REQUIRED)
    apphost = source / "TreeViewer"
    with apphost.open("rb") as stream:
        header = stream.read(20)
    if len(header) != 20 or header[:4] != b"\x7fELF" or header[18:20] != b"\x3e\x00":
        raise RuntimeError(f"Unexpected Linux executable architecture: {apphost}")

    with temporary.open("wb") as raw:
        with gzip.GzipFile(filename="", mode="wb", fileobj=raw, mtime=EPOCH) as compressed:
            with tarfile.open(fileobj=compressed, mode="w", format=tarfile.PAX_FORMAT) as archive:
                for path in files:
                    relative = path.relative_to(source)
                    info = tarfile.TarInfo(f"{prefix}/{relative.as_posix()}")
                    info.size = path.stat().st_size
                    info.mtime = EPOCH
                    info.uid = info.gid = 0
                    info.uname = info.gname = ""
                    info.mode = 0o755 if relative.name in LINUX_EXECUTABLES else 0o644
                    with path.open("rb") as stream:
                        archive.addfile(info, stream)

    with tarfile.open(temporary, "r:gz") as archive:
        members = archive.getmembers()
        roots = {member.name.split("/", 1)[0] for member in members}
        if roots != {prefix}:
            raise RuntimeError(f"Unexpected TAR roots: {sorted(roots)}")
        for member in members:
            path = Path(member.name)
            if path.is_absolute() or ".." in path.parts:
                raise RuntimeError(f"Unsafe archive path: {member.name}")
        for name in LINUX_REQUIRED:
            archive.getmember(f"{prefix}/{name}")
        for name in LINUX_EXECUTABLES:
            member = archive.getmember(f"{prefix}/{name}")
            if not member.mode & stat.S_IXUSR:
                raise RuntimeError(f"Executable bit missing: {member.name}")
    temporary.replace(output)
    print(f"{output.name}\t{output.stat().st_size}\t{sha256(output)}")


def package_modules(root, output_dir):
    source = root / "Modules/modules.tar.gz"
    output = output_dir / "TreeViewer-2.2.0-zh-CN-modules.tar.gz"
    if not source.is_file():
        raise RuntimeError(f"Missing module archive: {source}")
    with tarfile.open(source, "r:gz") as archive:
        archive.getmember("Modules/modules.json.gz")
    shutil.copyfile(source, output)
    print(f"{output.name}\t{output.stat().st_size}\t{sha256(output)}")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parent.parent)
    parser.add_argument("--output-dir", type=Path, default=Path("Binary/release-assets"))
    parser.add_argument("--platform", choices=("all", "Mac-x64", "Mac-arm64", "Linux-x64"), default="all")
    args = parser.parse_args()
    root = args.root.resolve()
    output_dir = args.output_dir if args.output_dir.is_absolute() else root / args.output_dir
    output_dir.mkdir(parents=True, exist_ok=True)
    if args.platform in ("all", "Mac-x64"):
        package_macos(root, output_dir, "Mac-x64", "x64")
    if args.platform in ("all", "Mac-arm64"):
        package_macos(root, output_dir, "Mac-arm64", "arm64")
    if args.platform in ("all", "Linux-x64"):
        package_linux(root, output_dir)
    package_modules(root, output_dir)
    return 0


if __name__ == "__main__":
    sys.exit(main())
