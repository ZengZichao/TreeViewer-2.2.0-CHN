# TreeViewer 中文版变更记录

本文件记录 `TreeViewer-2.2.0-CHN` 的中文本地化、构建/打包修复和文档体系状态。套件版本为 `2.2.0`，`TreeViewerCommandLine` 组件版本为 `1.3.1`。

## 2026-11-26：发布前最终复核

### 文档与声明

- 完成英文首页，并将中文首页保留为 `README_zh-CN.md`；
- 中英文首页和安装指南中的上游下载地址固定到 `v2.2.0`，避免 `latest` 随版本漂移；
- 修正对应源码声明：当前源码快照包含完整对应源码，未来分发二进制时必须在同一仓库或发布页面提供对应源码，不声称已经发布；
- 精确记录 Copyleft 组件的标签或提交，补齐 Windows MSI 中 `Microsoft_VC142_CRT_x64.msm` 的版本、哈希和 Microsoft 再分发条件；
- 精确说明 `verify-docs.py` 只比较检查前后的 `src/**` 哈希，外部基线需显式使用 `--source-sha256`。

### 当次验证

- 在隔离临时副本从当前源码重新构建 Windows 自包含候选包，未把构建产物写回源码仓库；
- 文档严格检查通过：312 项、0 错误、0 警告；
- Windows Release/ZIP 严格检查通过：483/483 文件 SHA-256 一致，15 项最低清单齐全，ZIP CRC 通过，5/5 本地化资源字节一致；
- 99/99 动态模块编译校验通过，模块索引只读核对通过；
- 从最终 ZIP 解压到隔离目录后，`TreeViewerCommandLine.exe` 能显示版本并加载模块，输入 `exit` 后以退出码 0 结束；
- 本地化契约检查覆盖 307 个源文件，0 个契约错误；脚本报告的字符串数量、代码差异和未翻译英文仍需结合上下文审查；
- 独立许可复核通过；源码仓库隐私与缓存扫描未发现个人标记、缓存目录或垃圾文件。

### 范围

- 没有修改 `src/**`，没有提交、推送、打标签或发布；
- 没有执行代码签名、公证、MSI 安装、三平台 GUI/CLI 运行、导出视觉检查或最终发布；脚本通过不替代这些验收；
- 候选包与报告只保留在隔离临时目录，不属于源码仓库内容。

## 2026-11-26：英文首页与中文首页分离

### 文档

- 新增根目录英文首页 `README.md`，供 GitHub 默认展示；
- 将原根目录 `Readme.md` 迁移为 `README_zh-CN.md`，保留完整中文内容并增加英文首页入口；
- 英文首页说明中文修改版身份、修改日期、上游作者、本地化范围、安装与构建、验证、隐私、AGPLv3、对应源码和第三方声明；
- 修正中文首页中已经过时的“ZIP 不完整、缺少命令行程序”描述，改为以当次构建和严格验证结果为准；
- 更新 `CONTRIBUTING.md`、`docs/README.md`、`docs/发布与产物验证.md` 中的首页路径和打包说明。

### 验证脚本

- `verify-docs.py` 同时要求英文首页 `README.md` 和中文首页 `README_zh-CN.md`；
- 分别检查英文首页的修改声明、作者、日期、安装、构建、许可与源码入口，以及中文首页的原有核心章节；
- 验证脚本仍默认只读；运行命令统一使用 `python -B`，避免生成 `scripts/__pycache__`。

### 范围

- 本次任务修改 Markdown 与 `scripts/verify-docs.py`，没有修改 `src/**`，没有构建、签名、提交、推送或发布；
- 上游 `LICENSE`、`Licence.rtf`、`CITATION.cff` 及英文原版仓库保持不变。

## 2026-11-26：中文文档体系完善

### 文档

- 重写当时根 `Readme.md`（现 `README_zh-CN.md`）的中文导航、安装、命令行、安全、构建、引用和验证说明；
- 修复大型树、Windows 产物、Linux 无管理员安装、安全边界和验证方法等本地锚点；
- 明确 GUI 与 CLI 均支持 PDF、SVG、PNG、TIFF，并说明 GUI 模块 `HelpText` 漏写 TIFF 不影响实际功能；
- 新增 `docs/全局设置.md`、`docs/命令行脚本与交互提示.md`、`docs/发布与产物验证.md`、`docs/模块本地化与签名.md`、`docs/维护与验证.md`、`docs/平台兼容性与安全.md`、`docs/常见问题.md`；
- 更新 `docs/README.md` 导航及安装、使用、命令行、模块、构建、翻译、差异和许可文档；
- 移除易过期的固定验证输出；文档脚本默认只读，`--json` 会写报告；
- 明确“本次未修改 `src/**`”只描述当前文档任务，不否认中文版形成阶段已有的源码改动。

### 引用与许可

- 根 README 的 CITATION 保留上游英文原文；
- `LICENSE`、`Licence.rtf`、`CITATION.cff` 保持上游原样；
- 中文说明指出 `10.5281/zenodo.7768344` 对应 2.1.0，2.2.0 使用 `10.5281/zenodo.10044388`（2023-10-26），并提供 2024 年论文 DOI `10.1002/ece3.10873`；
- 未修改任何法律文本、作者姓名、ORCID 或 DOI 元数据。

### 范围

本次文档任务只修改 Markdown：当时的根 `Readme.md`（现 `README_zh-CN.md`）、`CONTRIBUTING.md`、`docs/*.md` 和本文件。没有修改 `scripts/`、`src/`、`Modules/Readme.md`、`CITATION.cff`、`LICENSE` 或 `Licence.rtf`。

## 中文版形成阶段已包含的运行时改动

- 新增 `Zh` 与 `ZhSystemDialog` 中文运行时，在 XAML 加载前初始化；
- 嵌入五份 GUI 本地化资源：`ui-core.json`、`ui-editor.json`、`ui-modules.json`、`ui-xaml.json`、`ui-csharp.json`；
- 用户数据保护改为控件级 `NoTranslate`/`NoTranslateItems`；`Zh.AddUserData` 仅保留兼容 API，已废弃且为空实现；
- CLI 部分帮助和提示直接中文化，命令名和机器标识保持原样；
- 大量模块源码名称、说明、参数文本和 XML 注释汉化，ID、版本、作者和类型保留；
- 主程序与 CLI 项目许可元数据与 AGPLv3 正文对齐；
- 保留可用的 `Spreadalonia 1.0.4`；英文仓库写的 `1.0.5` 不在 NuGet 官方索引中，没有声称恢复到该版本。

这些改动是当前中文版源码现状，不是 2026-11-26 文档任务新引入的修改。

## 构建与打包修复

- 构建、签名、安装和模块生成脚本增加中文提示与 UTF-8 输出；
- Windows 签名脚本修正批次计算、空文件检查和错误处理；
- macOS 包装脚本正确引用五个参数，并从项目固定 `<Version>` 读取安装包版本；
- 模块生成器支持中文字体 PDF 渲染及无需私钥的 `--manuals-only`；
- `package-release.py` 强制检查可执行文件、许可、修改声明、第三方通知和字体许可，拒绝包含 PDB 的 Release，统一 ZIP 根目录并验证 CRC；
- Release 构建关闭调试符号并启用确定性源码路径映射，避免把构建机路径写入程序集；
- 各平台 Release 携带法律与声明文件，macOS 应用包 Resources 也包含这些文件，确保 DMG 与 PKG 均可提供；
- 文档补充 `--no-install`、`--verify`、`--manuals-only` 的写入边界和破坏性提醒。

## 中文模块包与 PDF 重建

- 中文模块包应由汉化源码重新编译、签名并导出，PDF 和索引由同一构建流程生成；
- 构建签名所用的私钥不得写入仓库或发布包，发布前须核对主程序信任公钥与构建环境公钥；
- 发布前需在临时副本重建当前快照的全部模块包和 PDF，完成后运行生成器 `--verify`，并另行检查 PDF 字体、排版和内容；
- 模块签名覆盖源码及约定的附加引用，不覆盖 PDF、索引或整个 TAR；`--manuals-only` 只重渲染手册，不改模块包、签名、索引或用户模块；
- 密钥轮换须先分发包含新公钥的主程序，再用新私钥重新签名全部模块；验收完成前不宣称“已验证通过”。

## 清理状态

- 中文副本未包含英文版非功能依赖的 `Thumbs.db` 和引用清单 `.bak`；
- 源码树不包含 `Release/` 与根目录发布 ZIP，构建产物可由构建脚本重新生成；
- 发布包必须携带 `LICENSE`、`Licence.rtf`、`NOTICE.txt`、`THIRD-PARTY-NOTICES.txt`、`CITATION.cff` 和字体许可；
- 文件清单、条目数和 SHA-256 随重新构建/打包变化，应在当次验证时生成。

## 验证状态

### 2026-11-26 发布前最终复核

- 在隔离临时副本完整执行 `BuildRelease.cmd Win-x64`，生成 483 个发布文件；15 项必需文件齐全，Release 中无 PDB；
- `package-release.py` 生成 483 个成员的 Windows ZIP；`verify-release.py --strict` 通过 10/10 项，Release/ZIP 逐文件 SHA-256 一致 483/483；
- 候选包 `TreeViewerCommandLine.exe` 冒烟测试可启动，输出中文版本/加载提示并正常退出；
- `verify-docs.py --strict-release` 检查 286 项、21 份文档，错误和警告均为 0；
- `verify-localization.py` 检查 307 个源码文件，契约违规为 0；`verify-modules.py` 编译 99/99 个动态模块；
- `sync-module-index.py` 核对 99 个模块条目和目录行，0 项元数据需要同步；
- 候选包中的 `MuPDFWrapper.dll` 为 40,621,056 字节，SHA-256 与 MuPDFCore 1.6.0 的 NuGet 载荷一致；
- 已补齐 `NOTICE.txt` 与 `THIRD-PARTY-NOTICES.txt`，第三方声明覆盖 74 个 NuGet 包、一个 .NET 运行时包及字体、GNU nano、MuPDFCore 和安装/构建工具；
- 源码树清理移除了 485 个重复/生成文件（412,319,039 字节），保留隔离临时目录中的旧产物以便复核；
- 对源码树、Release 和 ZIP 进行流式全量扫描，用户个人信息标记、缓存目录和垃圾文件均为 0；宽泛邮箱/路径命中已区分为第三方公开信息或上游原文；
- 最终并行 Agent 许可复核与隐私/仓库卫生复核均通过，无阻塞项；
- 上游 `LICENSE`、`Licence.rtf`、`CITATION.cff` 保持逐字节一致；没有修改英文原版仓库。

上述结果仅对应当次隔离构建的候选包，不表示已经提交、推送或发布。后续重建后必须重新生成并核对文件清单和哈希。

### 未执行

- 三平台 GUI/CLI 实际运行；
- PDF/SVG/PNG/TIFF 目标平台导出验收；
- Windows/macOS 签名、公证和安装器测试；
- Linux root 安装；
- 临时副本模块包/PDF 的最终 `--verify` 与视觉验收；
- 提交、推送或发布。

因此发布前脚本和候选包通过不代表三平台运行验收完成。.NET 7 已于 2024-05-14 停止支持，本次没有迁移运行时。
