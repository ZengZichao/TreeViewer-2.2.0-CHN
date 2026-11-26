#!/usr/bin/env python3
"""Exercise the built Windows CLI with the repository's sample tree."""

import argparse
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET
from pathlib import Path


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parent.parent)
    parser.add_argument("--release-dir", type=Path, default=Path("Release/Win-x64"))
    args = parser.parse_args()
    root = args.root.resolve()
    release_dir = args.release_dir if args.release_dir.is_absolute() else root / args.release_dir
    executable = release_dir / "TreeViewerCommandLine.exe"
    if not executable.is_file():
        parser.error(f"Missing {executable}")
    if not (root / "test.tbi").is_file():
        parser.error(f"Missing {root / 'test.tbi'}")

    with tempfile.TemporaryDirectory(prefix=".smoke-", dir=release_dir) as temporary:
        output = Path(temporary) / "smoke.svg"
        relative_output = output.relative_to(root).as_posix()
        commands = (
            'module list available\n'
            'file "test.tbi"\n'
            'open\n'
            'load\n'
            'Y\n'
            f'svg "{relative_output}"\n'
            'exit\n'
        ).encode("ascii")
        result = subprocess.run(
            [str(executable)],
            cwd=root,
            input=commands,
            stdout=subprocess.PIPE,
            stderr=subprocess.STDOUT,
            timeout=180,
        )
        text = result.stdout.decode("utf-8", "replace")
        errors = [
            marker
            for marker in (
                "指定的文件不存在",
                "尚未打开文件",
                "执行命令时发生错误",
                "未知命令",
            )
            if marker in text
        ]
        if result.returncode != 0 or errors or not output.is_file() or output.stat().st_size < 1000:
            print(text[-6000:])
            print(f"FAIL exit={result.returncode}, errors={errors}, svg_bytes={output.stat().st_size if output.is_file() else 0}")
            return 1
        try:
            document = ET.parse(output)
        except ET.ParseError as error:
            print(f"FAIL SVG parse: {error}")
            return 1
        if document.getroot().tag.rsplit("}", 1)[-1] != "svg":
            print(f"FAIL unexpected SVG root: {document.getroot().tag}")
            return 1
        print(f"PASS Windows CLI opened test.tbi and exported {output.stat().st_size} bytes of valid SVG")
    return 0


if __name__ == "__main__":
    sys.exit(main())
