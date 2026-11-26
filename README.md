# TreeViewer 2.2.0 — Simplified Chinese Localization

**[English](README.md) | [简体中文](README_zh-CN.md)**

<p align="center">
    <a href="https://treeviewer.org"><img src="Icons/Program/Banner.svg" alt="TreeViewer"></a>
</p>

[![DOI](https://zenodo.org/badge/DOI/10.5281/zenodo.10044388.svg)](https://doi.org/10.5281/zenodo.10044388)
[![License](https://img.shields.io/badge/license-AGPL--3.0--only-blue.svg)](LICENSE)

This repository is an **independent Simplified Chinese localization of [TreeViewer 2.2.0](https://github.com/arklumpus/TreeViewer)**, the cross-platform phylogenetic-tree viewer created by **Giorgio Bianchini, University of Bristol**.

- **Modification date:** 2026-11-26
- **License:** GNU Affero General Public License v3.0-only (`AGPL-3.0-only`)
- **Upstream release:** TreeViewer 2.2.0
- **Upstream endorsement:** none; the original author and project do not endorse this modification

The upstream `LICENSE`, `Licence.rtf`, and `CITATION.cff` are preserved byte-for-byte. This repository contains the complete corresponding source for the Chinese modifications, including localization resources, modified modules, build scripts, and legal notices. The original English repository has not been modified.

## About

TreeViewer draws and manipulates phylogenetic trees through a modular pipeline: file-type modules read trees, load modules prepare them, transformation modules process them, coordinate modules calculate node positions, and plotting modules draw branches, labels, legends, and other elements.

The application is written in C# and targets .NET 7. This source tree contains:

- the `TreeViewer` graphical application;
- the interactive `TreeViewerCommandLine` application for large trees and automation;
- Windows helpers such as `Stairs` and `Elevator`;
- `DebuggerClient`;
- module creation, signing, manual-rendering, and repository tools.

Module manuals are available from **Edit → Module Manager** and from the question-mark buttons in the interface. The current module catalog is in [Modules/Readme.md](Modules/Readme.md).

## Localization scope

The Chinese version includes:

- Chinese GUI resources and a runtime localization layer;
- Chinese command-line help and prompts while preserving command names and machine-readable identifiers;
- localized module source descriptions, parameters, and documentation;
- build, packaging, and signing-script fixes;
- alignment of project license metadata with the upstream AGPLv3 text;
- bilingual documentation and release notices.

User data, module IDs, versions, authors, type names, file formats, and other machine identifiers are not translated. For implementation details and known limits, see [docs/汉化版差异与验证.md](docs/汉化版差异与验证.md) and [docs/翻译规范.md](docs/翻译规范.md).

## Documentation

The Chinese documentation is the most detailed guide for this modified version:

| Document | Contents |
| --- | --- |
| [Installation](docs/安装.md) | Windows, macOS, Linux, offline and non-administrator installation |
| [User guide](docs/使用指南.md) | First launch, modules, associations, plotting, export, and safety |
| [Command line](docs/命令行.md) | Main-program options, interactive commands, module ordering, and security boundaries |
| [Global settings](docs/全局设置.md) | Built-in and module-provided settings |
| [Module catalog](docs/模块目录.md) | Repository structure, module types, loading, and installation |
| [Build and release](docs/构建与发布.md) | Publish profiles, installers, signing, and module repositories |
| [Release verification](docs/发布与产物验证.md) | Required files, legal notices, ZIP structure, hashes, and acceptance checks |
| [Translation conventions](docs/翻译规范.md) | Resource precedence, placeholders, user data, and terminology |
| [Localization and signing](docs/模块本地化与签名.md) | Source/dictionary/index/package/PDF relationships and signing limits |
| [Maintenance and verification](docs/维护与验证.md) | Verification scripts, prerequisites, and write boundaries |
| [Compatibility and security](docs/平台兼容性与安全.md) | .NET 7 end of support, SmartScreen, macOS permissions, and trust boundaries |
| [FAQ](docs/常见问题.md) | Installation, modules, export, build, verification, and citation issues |
| [License and citation](docs/许可与引用.md) | AGPLv3, copyright, third-party components, privacy, and citation notes |
| [Contributing](CONTRIBUTING.md) | Documentation, translation, module, and source contributions |

## Installation

Prebuilt Simplified Chinese packages are available from [GitHub Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases). The release page provides the complete corresponding source together with the binary packages. These packages are not code-signed or notarized; verify the source and SHA-256 checksums before installing.

### Windows

Download `TreeViewer-2.2.0-zh-CN-win-x64.zip` from [Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases), extract it, and run `TreeViewer.exe` inside `TreeViewer-2.2.0-zh-CN`. The portable package includes the self-contained .NET runtime and does not require a separate .NET installation.

If SmartScreen appears, verify the download source and file signature before selecting **More info → Run anyway**. The localized release process does not claim that code signing has been performed.

The upstream English installer remains available from the [original TreeViewer project](https://github.com/arklumpus/TreeViewer/releases/tag/v2.2.0), but it does not include this Chinese localization layer.

### macOS

Download the archive matching your Mac from [Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases):

- Intel: `TreeViewer-2.2.0-zh-CN-mac-x64.zip`
- Apple Silicon: `TreeViewer-2.2.0-zh-CN-mac-arm64.zip`

Unzip it and move `TreeViewer.app` to `/Applications`. These are unsigned builds. If Gatekeeper blocks the app, confirm its provenance, then right-click it and choose **Open**. See [docs/安装.md](docs/安装.md) for application paths, permissions, and associations.

The upstream Intel and Apple Silicon installers remain available from the [original TreeViewer project](https://github.com/arklumpus/TreeViewer/releases/tag/v2.2.0); they install the upstream English build.

### Linux

Download `TreeViewer-2.2.0-zh-CN-linux-x64.tar.gz` from [Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases), then run:

```bash
tar -xzf TreeViewer-2.2.0-zh-CN-linux-x64.tar.gz
cd TreeViewer-2.2.0-zh-CN-linux-x64
./TreeViewer
```

The self-contained x64 package requires a desktop environment for the GUI. Platform-specific requirements and desktop-integration limitations are documented in [docs/安装.md](docs/安装.md).

### Offline module installation

Download `TreeViewer-2.2.0-zh-CN-modules.tar.gz` from [Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases), then run from the application directory:

```cmd
TreeViewer.exe -I=modules.tar.gz
```

```bash
./TreeViewer -I=modules.tar.gz
```

On a manually installed macOS application, use:

```bash
/Applications/TreeViewer.app/Contents/MacOS/TreeViewer -I=modules.tar.gz
```

There must be no space between `-I` and `=`. This command resets the current user's installed-module list and installs the archive. Use `TreeViewer -I` to download all available modules when online; it also works without a display server. Module and settings storage is documented in [docs/安装.md](docs/安装.md).

## Getting started

1. Launch `TreeViewer` and choose **Install all available modules (recommended)** when prompted.
2. Read the privacy notice. Update checks and module downloads contact GitHub; Google Fonts downloads remain disabled unless explicitly enabled.
3. Configure file associations if desired. Windows may request administrator privileges; macOS uses system declarations and permissions; Linux requires a desktop environment and the relevant `xdg-*` tools.
4. Open [`test.tbi`](test.tbi) to test the installation. The file contains source code, so accept the trust prompt only if you trust or have reviewed it.
5. Compare the result with [`test.svg`](test.svg), then open your own tree through **File → Open** or the command-line `open` command.

Both the GUI export modules and the CLI support **PDF, SVG, PNG, and TIFF**. See [docs/使用指南.md](docs/使用指南.md) for the complete workflow.

## Command-line quick start

`TreeViewer` handles module installation, key generation, global options, and opening files. Interactive commands are provided by `TreeViewerCommandLine`:

```text
TreeViewer -I
TreeViewer -I=modules.tar.gz
TreeViewer --key ModuleKey
TreeViewerCommandLine
```

After starting `TreeViewerCommandLine`, enter `help` to list commands or `help <command>` for built-in help:

```text
module list available
file "path/to/tree.nwk"
open
load
module list enabled
option list
svg "output.svg"
exit
```

`open "path"` loads a file directly. The explicit sequence is `file` → `open` → `load`. `open` may display a source-code trust prompt, and `load` may ask whether to load suggested modules. The `system` command executes shell commands and `csc` compiles and executes C# files; use them only with trusted input. Full syntax, stdin scripting, and prompt answers are in [docs/命令行.md](docs/命令行.md) and [docs/命令行脚本与交互提示.md](docs/命令行脚本与交互提示.md).

## Build from source

The basic requirement is the .NET 7 SDK. .NET 7 reached end of support on 2024-05-14; this localization does not migrate the runtime. Review [docs/平台兼容性与安全.md](docs/平台兼容性与安全.md#2-net-7-已停止支持) before deploying it long term.

The release script accepts four targets:

```cmd
BuildRelease Win-x64
BuildRelease Linux-x64
BuildRelease Mac-x64
BuildRelease Mac-arm64
```

On Windows Command Prompt, these invoke the root `BuildRelease.cmd`. **The script deletes and rebuilds `Release/<platform>`.** Full installers additionally require the documented platform packaging and signing tools.

To build and verify a localized Windows portable ZIP:

```cmd
BuildRelease.cmd Win-x64
python -B scripts/package-release.py
python -B scripts/verify-docs.py --strict-release
python -B scripts/verify-release.py --strict
```

`package-release.py` overwrites the generated ZIP after checking the 15 mandatory files, rejecting PDB files, and verifying CRC. It does not sign the package. See [docs/构建与发布.md](docs/构建与发布.md) for target-specific prerequisites and [docs/发布与产物验证.md](docs/发布与产物验证.md) for release gates.

## Verification

Run the read-only documentation check from the repository root:

```bash
python -B scripts/verify-docs.py
```

It checks required English and Chinese documentation, Markdown fences, relative links and anchors, module metadata, command coverage, and legal-file identity. It records the `src/**` tree hash before and after the check and warns if that tree changes during the run; use `--source-sha256 <expected>` to compare the final hash with a separately fixed baseline. By default, the sibling `TreeViewer-2.2.0-ENG` directory is used as the upstream reference; use `--original "<path>"` if it is elsewhere.

Adding `--json <path>` writes a report. After rebuilding a release, use the strict documentation and release checks shown above. The localization and module checks are:

```bash
python -B scripts/verify-localization.py
python -B scripts/verify-modules.py
python -B scripts/sync-module-index.py
```

`verify-modules.py` needs the built `Release/Win-x64/TreeViewer.dll` and .NET reference packs. `sync-module-index.py` is read-only unless `--write` is supplied. Verification scripts do not replace GUI/CLI testing on the target platforms, signing, notarization, installer testing, or visual inspection of generated PDFs. The precise tested and untested scope is recorded in [CHANGELOG-zh-CN.md](CHANGELOG-zh-CN.md).

## Troubleshooting and known limitations

- **Missing modules:** run `TreeViewer -I`, or use `TreeViewer -I=modules.tar.gz` offline. A `Sequence contains no elements` error usually means no modules are installed for the current user.
- **Damaged module cache:** back up settings and keys before using `TreeViewer --clean`. `--clean-cache` also removes cached resources and should be used with care.
- **Incomplete archive:** ensure the localized ZIP was produced by `scripts/package-release.py` from a complete `Release/Win-x64`, not from an older upstream archive or a partial extraction.
- **Source-code prompts:** do not permanently trust unknown files merely to suppress a warning. `--install-unsigned`, `csc`, and `system` reduce trust boundaries or execute code.
- **Runtime support:** .NET 7 is out of support. This repository retains the upstream runtime target and does not claim a completed migration.
- **Platform acceptance:** script success does not establish three-platform GUI/CLI behavior, export fidelity, code signing, notarization, or installer success. Follow the acceptance matrix in [docs/发布与产物验证.md](docs/发布与产物验证.md#6-目标平台验收矩阵).

## License and attribution

TreeViewer is licensed under the **GNU Affero General Public License v3**. The authoritative texts and notices are:

- [LICENSE](LICENSE) — complete upstream AGPLv3 text;
- [Licence.rtf](Licence.rtf) — upstream copyright, privacy, third-party library, and license information;
- [NOTICE.txt](NOTICE.txt) — modification statement, date, upstream attribution, and source-availability notice;
- [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) — distributed-component inventory, source locations, license texts, and attribution;
- [CITATION.cff](CITATION.cff) — unchanged upstream citation metadata;
- [src/TreeViewer/Fonts/LICENSE.txt](src/TreeViewer/Fonts/LICENSE.txt) — bundled-font license.

### Corresponding source

This repository is the complete corresponding source for the Chinese modifications. When distributing a binary built from it, publish the matching source and binary from the same GitHub repository/release page and retain the notices shipped with the package. This follows the corresponding-source requirements of AGPLv3; see [docs/许可与引用.md](docs/许可与引用.md) for the detailed explanation.

### Third-party components

The application includes components under AGPL, GPL, LGPL, MIT, Apache-2.0, BSD, and other terms. Their individual notices remain applicable. Copyleft component source locations, LGPL replacement/relinking information, and package-provided notices are collected in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt); that file supplements rather than replaces the original component licenses.

The original authors retain their copyrights. Module copyright belongs to each module's author. Chinese explanations do not become new statements by the upstream author and do not change the software license.

## Citation

Cite the upstream software using its original English title and author names. The `CITATION.cff` file and upstream README citation are intentionally unchanged. For TreeViewer 2.2.0, use the Zenodo record:

> Bianchini, G., & Sánchez-Baracaldo, P. (2023). **TreeViewer - Cross-platform software to draw phylogenetic trees (Version 2.2.0)** [Computer software]. Zenodo. https://doi.org/10.5281/zenodo.10044388

The associated 2024 paper is:

> Bianchini, G., & Sánchez-Baracaldo, P. (2024). **TreeViewer: Flexible, modular software to visualise and manipulate phylogenetic trees.** Ecology and Evolution, 14(2). https://doi.org/10.1002/ece3.10873

The upstream README/CFF citation uses DOI `10.5281/zenodo.7768344`, which corresponds to version 2.1.0. It is preserved rather than rewritten; see [docs/许可与引用.md](docs/许可与引用.md#7-引用格式) for details.

## Privacy

TreeViewer may check for application and module updates and connect to GitHub; these connections can disclose information such as the user's IP address to the hosting service. The GUI requests consent on first use. Google Fonts downloads are disabled by default and require explicit consent. Offline deployment can use `-I=modules.tar.gz`. See the unchanged upstream [Licence.rtf](Licence.rtf) and [docs/平台兼容性与安全.md](docs/平台兼容性与安全.md) for the full privacy and security context.
