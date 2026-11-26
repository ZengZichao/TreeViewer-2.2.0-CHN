#!/usr/bin/env python3
"""Check that the Chinese build directs users to its own public repository."""

import sys
from pathlib import Path


def main():
    root = Path(__file__).resolve().parent.parent
    settings = (root / "src/TreeViewer/CoreClasses/GlobalSettings.cs").read_text(encoding="utf-8-sig")
    update = (root / "src/TreeViewer/Windows/UpdateWindow.axaml.cs").read_text(encoding="utf-8-sig")
    feedback = (root / "src/Modules/Feedback.cs").read_text(encoding="utf-8-sig")
    http = (root / "src/TreeViewer/CoreClasses/Modules.cs").read_text(encoding="utf-8-sig")
    failures = []
    expected = (
        ('ProgramRepository = "ZengZichao/TreeViewer-2.2.0-CHN"', settings),
        ('https://raw.githubusercontent.com/ZengZichao/TreeViewer-2.2.0-CHN/main/Modules/', settings),
        ('Settings.ModuleRepositoryBaseUri == UpstreamModuleRepository', settings),
        ("https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases/latest", update),
        ("https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/issues", feedback),
        ('UserAgent.ParseAdd("ZengZichao/TreeViewer-2.2.0-CHN")', http),
    )
    for text, source in expected:
        if text not in source:
            failures.append(f"missing {text}")
    for path in (root / "src").rglob("*.cs"):
        source = path.read_text(encoding="utf-8-sig")
        if "https://github.com/arklumpus/TreeViewer/releases" in source:
            failures.append(f"upstream release URL remains in {path.relative_to(root)}")
    if failures:
        for failure in failures:
            print(f"FAIL {failure}")
        return 1
    print("PASS update, module repository, release page, and feedback URLs target the Chinese repository")
    return 0


if __name__ == "__main__":
    sys.exit(main())
