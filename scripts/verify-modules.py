#!/usr/bin/env python3
"""Compile every dynamic TreeViewer module against the built application."""

import argparse
import concurrent.futures
import locale
import os
import subprocess
import sys
import tempfile
from pathlib import Path


def main():
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="backslashreplace")
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parent.parent)
    parser.add_argument("--release-dir", type=Path, default=Path("Release/Win-x64"))
    parser.add_argument("--reference-pack", type=Path)
    parser.add_argument("--jobs", type=int, default=min(8, os.cpu_count() or 2))
    args = parser.parse_args()
    root = args.root.resolve()
    release_dir = args.release_dir if args.release_dir.is_absolute() else root / args.release_dir
    release_dir = release_dir.resolve()
    if not (release_dir / "TreeViewer.dll").is_file():
        parser.error(f"Missing {release_dir / 'TreeViewer.dll'}; build TreeViewer first")
    reference_pack = args.reference_pack
    if reference_pack is None:
        packs = (Path(os.environ.get("ProgramFiles", r"C:\Program Files")) / "dotnet/packs/Microsoft.NETCore.App.Ref").glob("*")
        candidates = sorted((pack for pack in packs if pack.is_dir()), key=lambda pack: pack.name, reverse=True)
        if candidates:
            reference_pack = candidates[0] / "ref" / ("net" + candidates[0].name.split(".")[0] + ".0")
    if reference_pack is None or not reference_pack.is_dir():
        parser.error("Could not locate a .NET reference pack; supply --reference-pack")
    csc = Path(os.environ.get("ProgramFiles", r"C:\Program Files")) / "dotnet/sdk"
    sdks = sorted((pack for pack in csc.glob("*") if (pack / "Roslyn/bincore/csc.dll").is_file()), key=lambda pack: pack.name, reverse=True)
    if not sdks:
        parser.error("Could not locate the .NET SDK Roslyn compiler")
    sdk = sdks[0]
    sources = sorted((root / "src/Modules").glob("*.cs"))
    with tempfile.TemporaryDirectory(prefix="treeviewer-modules-") as temporary:
        temporary = Path(temporary)

        def compile_module(source):
            reference_file = root / "src/Modules/references" / f"{source.name}.references"
            if not reference_file.is_file():
                return source.name, False, f"Missing {reference_file}"
            references = {path.name: path for path in reference_pack.glob("*.dll")}
            for name in reference_file.read_text(encoding="utf-8-sig").splitlines():
                name = name.strip()
                if not name:
                    continue
                if name.startswith("System.Private."):
                    continue
                if name.startswith("System.") or name == "netstandard.dll":
                    path = reference_pack / name
                else:
                    path = release_dir / name
                if not path.is_file():
                    return source.name, False, f"Missing reference {name} ({path})"
                references[name] = path
            output = temporary / f"{source.stem}.dll"
            command = ["dotnet", str(sdk / "Roslyn/bincore/csc.dll"), "-nologo", "-nostdlib+", "-noconfig", "-target:library", "-langversion:10.0", f"-out:{output}"]
            command.extend(f"-reference:{path}" for path in references.values())
            command.append(str(source))
            result = subprocess.run(command, capture_output=True, text=True, encoding=locale.getpreferredencoding(False), errors="replace")
            return source.name, result.returncode == 0, (result.stdout + result.stderr).strip()

        failures = []
        with concurrent.futures.ThreadPoolExecutor(max_workers=args.jobs) as executor:
            for name, passed, message in executor.map(compile_module, sources):
                if not passed:
                    failures.append((name, message))
        print(f"Compiled {len(sources) - len(failures)}/{len(sources)} dynamic modules with Roslyn from {sdk.name}")
        for name, message in failures:
            print(f"FAIL {name}\n{message}")
        return 0 if not failures else 1


if __name__ == "__main__":
    sys.exit(main())
