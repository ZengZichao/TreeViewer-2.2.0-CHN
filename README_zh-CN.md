# TreeViewer 2.2.0 中文文档

[English](README.md) | 简体中文

<p align="center">
    <a href="https://treeviewer.org"><img src="Icons/Program/Banner.svg" alt="TreeViewer"></a>
</p>

[![DOI](https://zenodo.org/badge/DOI/10.5281/zenodo.10044388.svg)](https://doi.org/10.5281/zenodo.10044388)

> 本 README 及 `docs/` 面向 TreeViewer 2.2.0 中文工作副本编写，命令与行为均以本副本的源码和脚本为依据。`LICENSE`、`Licence.rtf` 和 `CITATION.cff` 均保留上游英文原文，不作翻译或元数据改写。上游 CITATION 与 2.2.0 Zenodo 记录的差异见[许可与引用.md](docs/许可与引用.md#7-引用格式)。

## 项目介绍

**TreeViewer** 是跨平台的系统发育树绘图程序。它采用模块化设计：文件类型模块读取树，加载模块决定如何把树放入内存，转换模块处理树，坐标模块计算节点位置，绘图操作模块绘制分支、标签、图例等，最终共同生成树图。

程序使用 C# 和 .NET 7 编写，包含：

- 图形界面主程序 `TreeViewer`；
- 交互式命令行程序 `TreeViewerCommandLine`，适合处理无法实时预览的大型树；
- Windows 文件关联提权辅助程序 `Stairs` 与 `Elevator`；
- 调试辅助程序 `DebuggerClient`；
- 模块创建、签名和仓库构建工具。

模块手册可在“编辑 → 模块管理器”中查看，也可点击界面中的问号按钮。完整模块清单见 [Modules/Readme.md](Modules/Readme.md)。

## 中文文档索引

| 文档 | 内容 |
| --- | --- |
| [docs/安装.md](docs/安装.md) | Windows、macOS、Linux 安装；离线与无管理员安装 |
| [docs/使用指南.md](docs/使用指南.md) | 首次启动、模块、文件关联、绘图、导出与安全提示 |
| [docs/命令行.md](docs/命令行.md) | 主程序启动参数、交互式命令、模块顺序和安全边界 |
| [docs/命令行脚本与交互提示.md](docs/命令行脚本与交互提示.md) | stdin 脚本、提示回答、附件添加和自动化边界 |
| [docs/全局设置.md](docs/全局设置.md) | 内置全局设置、模块扩展设置和写入行为 |
| [docs/模块目录.md](docs/模块目录.md) | 模块仓库结构、类型、加载与安装 |
| [docs/模块开发.md](docs/模块开发.md) | 模板、接口、参数、手册、签名与发布 |
| [docs/模块本地化与签名.md](docs/模块本地化与签名.md) | 源码、字典、索引、模块包、PDF 与签名边界 |
| [docs/构建与发布.md](docs/构建与发布.md) | 四平台发布目标、安装器、签名和模块仓库 |
| [docs/发布与产物验证.md](docs/发布与产物验证.md) | 15 项最低门槛、法律文件随包、ZIP 根目录、CRC、SHA-256 和验收 |
| [docs/翻译规范.md](docs/翻译规范.md) | 本地化资源、占位符、用户数据和术语规范 |
| [docs/汉化版差异与验证.md](docs/汉化版差异与验证.md) | 与英文版的实际差异、验证方法和已知边界 |
| [docs/维护与验证.md](docs/维护与验证.md) | 九个 Python 脚本的用途、前提和写入行为 |
| [docs/平台兼容性与安全.md](docs/平台兼容性与安全.md) | .NET 7 EOL、SmartScreen、macOS 权限、Linux 与信任边界 |
| [docs/常见问题.md](docs/常见问题.md) | 安装、模块、导出、构建、验证和引用故障 |
| [docs/许可与引用.md](docs/许可与引用.md) | AGPLv3、版权、第三方库、隐私和引用说明 |
| [CONTRIBUTING.md](CONTRIBUTING.md) | 文档、翻译、模块和源码贡献流程 |

## 安装 TreeViewer

[GitHub Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases) 提供预构建的中文程序包，并在同一发布页面提供完整对应源码。这些程序包未进行代码签名或公证；安装前请核对来源和 SHA-256 校验值。

### Windows

从 [Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases) 下载 `TreeViewer-2.2.0-zh-CN-win-x64.zip`，解压后运行 `TreeViewer-2.2.0-zh-CN` 目录中的 `TreeViewer.exe`。便携包已包含自包含 .NET 运行时，无需另行安装 .NET。

若出现 SmartScreen 提示，应先确认下载来源和文件签名，再决定是否选择“更多信息 → 仍要运行”。中文发布流程不声称已完成代码签名。

[上游原版发布页](https://github.com/arklumpus/TreeViewer/releases/tag/v2.2.0)仍提供英文安装器，但不包含本中文汉化层。

### macOS

根据 Mac 架构从 [Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases) 下载对应压缩包：

- Intel：`TreeViewer-2.2.0-zh-CN-mac-x64.zip`
- Apple Silicon：`TreeViewer-2.2.0-zh-CN-mac-arm64.zip`

解压后将 `TreeViewer.app` 移到 `/Applications`。这些构建未签名；若 Gatekeeper 阻止打开，请先确认来源，再右键应用并选择“打开”。文件访问权限与双击关联的额外说明见[使用指南](docs/使用指南.md#macos-文件权限与关联)。

[上游原版发布页](https://github.com/arklumpus/TreeViewer/releases/tag/v2.2.0)仍提供 Intel 与 Apple Silicon 安装包，但安装的是上游英文版。

### Linux

从 [Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases) 下载 `TreeViewer-2.2.0-zh-CN-linux-x64.tar.gz`，然后执行：

```bash
tar -xzf TreeViewer-2.2.0-zh-CN-linux-x64.tar.gz
cd TreeViewer-2.2.0-zh-CN-linux-x64
./TreeViewer
```

该自包含 x64 程序包的 GUI 需要桌面环境。平台具体要求与桌面集成限制见[安装.md](docs/安装.md)。

### 离线或无管理员安装模块

模块和设置按用户保存：

- Windows：`%LOCALAPPDATA%/TreeViewer`；
- Linux/macOS：`$HOME/.local/share/TreeViewer`。

从 [Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases) 下载 `TreeViewer-2.2.0-zh-CN-modules.tar.gz`，在程序目录执行：

```cmd
TreeViewer.exe -I=modules.tar.gz
```

```bash
./TreeViewer -I=modules.tar.gz
```

macOS 手动安装的应用内可执行文件路径为：

```bash
/Applications/TreeViewer.app/Contents/MacOS/TreeViewer -I=modules.tar.gz
```

`-I` 与等号之间不能有空格。该操作会重置当前用户的已安装模块列表并安装归档中的模块。联网安装全部模块使用 `TreeViewer -I`；无显示服务器的headless环境也可用此命令，不必先启动 GUI。

## 入门

1. 首次启动后，在欢迎窗口选择“安装所有可用模块（推荐）”。缺少模块时，部分读取、转换和绘图功能不可用。
2. 阅读隐私提示。更新检查和模块下载会连接 GitHub；Google Fonts 默认关闭，只有明确同意后才会下载字体。
3. 安装模块后，Windows/Linux 会询问要关联的扩展名；macOS 通过应用声明和系统权限处理关联。
4. 打开根目录的 [`test.tbi`](test.tbi) 验证安装。该文件包含源代码，程序会要求确认信任来源；仅在信任文件作者或已审查代码时同意。
5. 正常结果应类似 [`test.svg`](test.svg)。随后可通过“文件 → 打开”或命令行 `open` 加载自己的树。

更完整的操作流程见[使用指南.md](docs/使用指南.md)。

## 命令行速览

主程序负责安装模块、生成密钥、设置全局选项和打开文件；交互式命令由 `TreeViewerCommandLine` 提供。启动交互式程序后输入 `help` 可列出命令，输入 `help <命令名>` 查看内置帮助。

```text
TreeViewer -I
TreeViewer -I=modules.tar.gz
TreeViewer --key ModuleKey
TreeViewerCommandLine
```

交互式示例：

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

`open "路径"` 会自动加载文件；需要分步控制时使用上面的 `file` → `open` → `load`。`open` 可能触发源代码信任提示，`load` 可能询问是否加载建议模块。GUI 导出模块和 CLI 均支持 **PDF、SVG、PNG、TIFF**。`system` 会执行系统 Shell 命令，`csc` 会编译并执行 C# 文件。完整语法、stdin 脚本、提示回答和安全边界见[命令行.md](docs/命令行.md)与[命令行脚本与交互提示.md](docs/命令行脚本与交互提示.md)。

## 故障排查与已知问题

### 模块未安装

若 `module list available` 报 `Sequence contains no elements`，通常是因为从未启动 GUI 安装模块，或当前用户没有模块数据。执行：

```text
TreeViewer -I
```

离线机器使用：

```text
TreeViewer -I=modules.tar.gz
```

模块缓存损坏时，可先备份设置和密钥，再使用 `TreeViewer --clean`。`--clean-cache` 会删除模块缓存及其资源文件，通常应优先使用 `--clean`。

### 发布产物与对应源码

`Release/`、`Binary/` 和根目录发布 ZIP 均为可再生成产物，不纳入版本库。公开发布在 [GitHub Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases) 提供 Windows、macOS、Linux 程序包和中文模块归档，并在同一页面提供完整对应源码。构建与打包脚本会要求随附 `LICENSE`、`Licence.rtf`、`NOTICE.txt`、`THIRD-PARTY-NOTICES.txt`、`CITATION.cff` 和字体许可。实际安装包发布前仍需按[发布与产物验证.md](docs/发布与产物验证.md)核对清单和运行验收。

### 文件关联

- Windows 写入 `HKEY_CLASSES_ROOT` 需要管理员权限。程序会通过盾牌按钮请求提权；拒绝提权时仍可手动打开文件。
- Linux 需要桌面环境及 `xdg-mime`、`xdg-icon-resource`、`xdg-desktop-menu` 等工具。无桌面服务器不必设置关联。
- macOS 若双击或拖放无法打开文件，请在“系统设置 → 隐私与安全性 → 完全磁盘访问权限”中加入 TreeViewer，然后重启应用。

### 安全提示

不要为了消除提示而永久信任未知文件。`--install-unsigned` 会允许无签名或签名无效的模块；`csc` 与 `system` 具有代码或命令执行能力；`-d` 会在打开后删除输入树文件。详见[命令行安全边界](docs/命令行.md#14-安全边界)和[平台兼容性与安全.md](docs/平台兼容性与安全.md)。

### Linux

- 某些文件管理器不显示自定义图标，但双击仍可能正常打开。
- GUI 在 Linux 上可能把文字转换为路径，含大量标签时会占用更多内存；可减少叶端标签或使用命令行导出。
- CentOS 7 的 `more` 不支持安装器使用的 `-e`，可能无法显示许可页；这不影响安装，完整许可位于 `LICENSE` 和 `Licence.rtf`。

### macOS

- 触控板请用双指上下滚动缩放，不支持双指捏合缩放。
- macOS Catalina 上，应用关闭时双击树文件可能无法启动应用；先打开应用再操作。上游建议升级到更新的 macOS。

## 从源码构建

基本要求是 .NET 7 SDK；.NET 7 已于 2024-05-14 停止支持，长期部署应评估迁移到受支持运行时，详见[平台兼容性与安全.md](docs/平台兼容性与安全.md#2-net-7-已停止支持)。发布脚本接受四个目标：

```cmd
BuildRelease Win-x64
BuildRelease Linux-x64
BuildRelease Mac-x64
BuildRelease Mac-arm64
```

在 Windows 命令提示符中，上述命令实际调用根目录的 `BuildRelease.cmd`。脚本会清理对应 `Release/<平台>` 输出、复制资源并发布项目。完整安装器还需要 WiX、代码签名证书、macOS 开发者证书及相应打包工具，详见[构建与发布.md](docs/构建与发布.md)。

## 模块开发与翻译

- 模块接口和模板：[docs/模块开发.md](docs/模块开发.md)
- 当前模块快照的中文说明：[Modules/Readme.md](Modules/Readme.md)（条目数量以验证脚本当次输出为准）
- 界面翻译资源与术语：[docs/翻译规范.md](docs/翻译规范.md)
- 中文版相对英文版的实际改动：[docs/汉化版差异与验证.md](docs/汉化版差异与验证.md)

## 许可与引用

TreeViewer 主程序按 GNU Affero General Public License v3 授权。权威许可文本为 [LICENSE](LICENSE)；[Licence.rtf](Licence.rtf) 另含隐私、第三方库和完整许可说明。中文修改声明及对应源码入口见 [NOTICE.txt](NOTICE.txt)，随附组件的许可通知见 [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt)。模块作者的版权归各自作者所有；官方仓库中的模块按同一许可发布。

### CITATION（保留英文原文）

以下为上游 README 的 CITATION 原文，不作中文替换：

> _Bianchini, G., & Sánchez-Baracaldo, P._ (2023). **TreeViewer - Cross-platform software to draw phylogenetic trees (Version 2.2.0)** [Computer software]. https://doi.org/10.5281/zenodo.7768344

上游这段英文和 [`CITATION.cff`](CITATION.cff) 中的 DOI 实际对应 **2.1.0**，保留它们是为了不篡改上游元数据。引用 2.2.0 请使用 DOI `10.5281/zenodo.10044388`（2023-10-26）；2024 年论文 DOI 为 `10.1002/ece3.10873`。中文说明、差异和完整引用格式见[许可与引用.md](docs/许可与引用.md#7-引用格式)。

## 文档验证

在工作副本根目录运行：

```bash
python -B scripts/verify-docs.py
```

默认脚本只读，检查中英文首页、文档完整性、相对链接、模块条目、命令与启动参数覆盖和许可文件一致性；它在检查前后分别记录 `src/**` 树哈希，若期间发生变化则发出警告。使用 `--source-sha256 <期望值>` 可与另行固定的基线比较。它不会构建、安装、发布或修改源码。添加 `--json <路径>` 会写 JSON 报告，不能再视为只读。九个脚本的写入行为和动态验证说明见[维护与验证.md](docs/维护与验证.md)，验证边界见[汉化版差异与验证.md](docs/汉化版差异与验证.md#4-验证方法)。
