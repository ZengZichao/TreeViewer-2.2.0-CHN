# TreeViewer 中文文档索引

本目录是 TreeViewer 2.2.0 中文工作副本的文档入口。内容以当前源码、脚本和英文上游 `v2.2.0` 为依据；许可正文、作者信息和引用元数据保留原文。

## 按用途阅读

### 初次使用

1. [项目 README（英文首页）](../README.md) / [中文首页](../README_zh-CN.md)
2. [安装指南](安装.md)
3. [使用指南](使用指南.md)
4. [模块目录](模块目录.md)
5. [常见问题](常见问题.md)

### 命令行与大型树

1. [命令行指南](命令行.md)
2. [命令行脚本与交互提示](命令行脚本与交互提示.md)
3. [使用指南：大型树](使用指南.md#8-大型树)
4. [全局设置](全局设置.md)
5. [模块目录](模块目录.md)

### 开发与维护模块

1. [模块开发指南](模块开发.md)
2. [模块本地化与签名](模块本地化与签名.md)
3. [模块目录中文说明](模块目录.md)
4. [当前模块快照目录](../Modules/Readme.md)
5. [维护与验证](维护与验证.md)

### 构建与发布

1. [构建与发布](构建与发布.md)
2. [发布与产物验证](发布与产物验证.md)
3. [平台兼容性与安全](平台兼容性与安全.md)
4. [当前 Windows 产物核对](汉化版差异与验证.md#3-当前-windows-产物核对)

### 翻译与文档

1. [翻译规范](翻译规范.md)
2. [贡献指南](../CONTRIBUTING.md)
3. [汉化版差异与验证](汉化版差异与验证.md)
4. [中文版变更记录](../CHANGELOG-zh-CN.md)

### 许可与引用

1. [许可、版权与引用](许可与引用.md)
2. [LICENSE](../LICENSE)
3. [Licence.rtf](../Licence.rtf)
4. [CITATION.cff](../CITATION.cff)
5. `NOTICE.txt`：中文修改版声明
6. `THIRD-PARTY-NOTICES.txt`：第三方组件许可与署名汇总

## 文档列表

| 文件 | 说明 |
| --- | --- |
| [安装.md](安装.md) | 三平台安装、离线、无管理员和 headless 部署 |
| [使用指南.md](使用指南.md) | 模块流水线、附件、节点、绘图、导出、关联、安全和排障 |
| [命令行.md](命令行.md) | 主程序选项、交互式命令、模块依赖顺序和安全边界 |
| [命令行脚本与交互提示.md](命令行脚本与交互提示.md) | stdin 脚本、附件添加提示、文件签名和自动化注意事项 |
| [全局设置.md](全局设置.md) | 内置设置、模块扩展设置、恢复默认和写入行为 |
| [模块目录.md](模块目录.md) | 仓库结构、模块类型、加载/安装和离线部署 |
| [模块开发.md](模块开发.md) | 模板、接口、参数、手册、签名和仓库发布 |
| [模块本地化与签名.md](模块本地化与签名.md) | 五个资源、源码/字典/索引/包/PDF 关系和签名边界 |
| [构建与发布.md](构建与发布.md) | 四平台 PublishProfile、安装器、签名、公证和模块仓库 |
| [发布与产物验证.md](发布与产物验证.md) | 15 项最低清单、法律文件随包、源码树边界、ZIP 根目录、CRC、SHA-256 和验收矩阵 |
| [翻译规范.md](翻译规范.md) | 字典优先级、占位符、用户数据、术语和验证 |
| [汉化版差异与验证.md](汉化版差异与验证.md) | 中英文实际差异、历史范围、产物核对和未测试范围 |
| [维护与验证.md](维护与验证.md) | 九个 Python 脚本用途、写入行为和维护流程 |
| [平台兼容性与安全.md](平台兼容性与安全.md) | .NET 7 EOL、SmartScreen、macOS 权限、Linux Shell 和信任边界 |
| [常见问题.md](常见问题.md) | 安装、模块、命令行、导出、构建、验证和引用故障 |
| [许可与引用.md](许可与引用.md) | AGPLv3、版权、第三方库、隐私和引用差异 |
| [README.md](README.md) | 本索引 |

## 当前状态与历史范围

- 中文版在 `src/**` 中加入本地化运行时、CLI 中文提示、模块源码、构建修复和许可元数据修正；
- 当前模块快照的中文目录与英文元数据保留对应关系，具体条目数量由验证脚本当次输出；
- `LICENSE`、`Licence.rtf`、`CITATION.cff` 和字体许可保持上游原文；`NOTICE.txt` 记录中文修改声明，`THIRD-PARTY-NOTICES.txt` 汇总随包第三方组件许可与署名；
- `Release/`、`Binary/` 和根目录发布归档均为可再生成产物，不纳入版本库；公开下载以 [GitHub Releases](https://github.com/ZengZichao/TreeViewer-2.2.0-CHN/releases) 为准；
- 发布资产包括 Windows x64 ZIP、macOS Intel/Apple Silicon ZIP、Linux x64 TAR.GZ 和中文模块 TAR.GZ；完整对应源码与二进制在同一发布页面提供；
- 中文 Windows 打包采用 15 项最低清单，法律、修改声明、第三方声明、引用和字体许可文件必须随包提供；
- 文件数量、逐文件哈希和归档 SHA-256 均以 `scripts/verify-release.py --strict`、`scripts/verify-docs.py --strict-release` 和 `scripts/package-platform-release.py` 的当次实际输出为准；
- 英文首页与中文首页共同提供下载、安装、构建和验证入口；`verify-docs.py` 检查中英文首页及文档链接。

## 验证

文档与合规检查（默认只读）：

```bash
python -B scripts/verify-docs.py
python -B scripts/verify-docs.py --strict-release
python -B scripts/verify-release.py --strict
python -B scripts/verify-public-release.py
```

`verify-docs.py` 默认校验源码树，不要求中文 ZIP 存在，也不会因 ZIP 不存在而警告；若 ZIP 已存在，则检查 CRC 和 15 项最低清单。`--strict-release` 要求 ZIP 存在，检查 CRC，并把 15 项最低清单中的缺失成员视为错误。`verify-release.py --strict` 用于已重建的 Release/ZIP，核对逐文件一致性、运行时配置和本地化资源。严格检查通过不替代目标平台运行、签名或公证测试。

现有本地化诊断（默认只读）：

```bash
python scripts/verify-localization.py
```

本地化脚本会区分契约错误、字符串数量警告、代码差异审查和未翻译英文，应结合[验证说明](汉化版差异与验证.md#4-验证方法)阅读。为 `verify-docs.py` 添加 `--json <路径>` 会写报告；`verify-localization.py --json` 同样会写文件。九个脚本的完整写入行为见[维护与验证.md](维护与验证.md#1-脚本一览)。`verify-public-release.py` 只读检查更新、模块仓库、发布页和反馈地址；`smoke-test-windows.py` 使用当前用户已安装模块运行 CLI 并导出临时 SVG。

文档脚本检查当前必需文档集中的本地链接与锚点，但通过不等于三平台 GUI/CLI 已完成运行测试。本次另对全部新增和修改文档执行了独立链接/锚点检查，作为交叉核对。
