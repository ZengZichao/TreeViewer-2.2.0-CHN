#!/usr/bin/env python3
"""Package and verify the self-contained Chinese Windows release."""

import argparse
import hashlib
import sys
import zipfile
from pathlib import Path

ARCHIVE_ROOT = "TreeViewer-2.2.0-zh-CN"

REQUIRED_FILES = (
    "TreeViewer.exe",
    "TreeViewer.dll",
    "TreeViewerCommandLine.exe",
    "TreeViewerCommandLine.dll",
    "DebuggerClient.exe",
    "Elevator.exe",
    "Stairs.exe",
    "BuildRepositoryModuleDatabase.exe",
    "LICENSE",
    "Licence.rtf",
    "NOTICE.txt",
    "THIRD-PARTY-NOTICES.txt",
    "CITATION.cff",
    "Fonts/LICENSE.txt",
    "nano.exe",
)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parent.parent)
    parser.add_argument("--release-dir", type=Path, default=Path("Release/Win-x64"))
    parser.add_argument("--output", type=Path, default=Path("TreeViewer-2.2.0-zh-CN-win-x64.zip"))
    args = parser.parse_args()
    root = args.root.resolve()
    release_dir = args.release_dir if args.release_dir.is_absolute() else root / args.release_dir
    output = args.output if args.output.is_absolute() else root / args.output
    missing = [name for name in REQUIRED_FILES if not (release_dir / name).is_file()]
    if missing:
        parser.error(f"Release is incomplete; missing: {', '.join(missing)}")
    debug_symbols = sorted(path for path in release_dir.rglob("*.pdb") if path.is_file())
    if debug_symbols:
        parser.error(f"Release contains debug symbols; rebuild without PDB files: {', '.join(path.relative_to(release_dir).as_posix() for path in debug_symbols)}")
    files = sorted(path for path in release_dir.rglob("*") if path.is_file() and path.suffix.lower() != ".pdb")
    archive_root = ARCHIVE_ROOT
    temporary = output.with_suffix(".zip.tmp")
    with zipfile.ZipFile(temporary, "w", compression=zipfile.ZIP_DEFLATED, compresslevel=6) as archive:
        for path in files:
            archive.write(path, f"{archive_root}/{path.relative_to(release_dir).as_posix()}")
    with zipfile.ZipFile(temporary) as archive:
        bad_member = archive.testzip()
        if bad_member:
            temporary.unlink()
            parser.error(f"ZIP CRC verification failed: {bad_member}")
        names = set(archive.namelist())
        for name in REQUIRED_FILES:
            if f"{archive_root}/{name}" not in names:
                temporary.unlink()
                parser.error(f"ZIP is missing required file: {name}")
    temporary.replace(output)
    digest = hashlib.sha256(output.read_bytes()).hexdigest()
    print(f"Packaged {len(files)} files ({output.stat().st_size} bytes): {output}")
    print(f"SHA-256: {digest}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
