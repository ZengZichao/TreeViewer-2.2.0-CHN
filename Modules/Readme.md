# TreeViewer 模块仓库中文目录

本目录包含 TreeViewer 2.2.0 的 **99 个中文模块**。模块源码、名称、功能说明和程序内手册均已汉化，并使用汉化版构建环境中的私钥重新签名；已通过 `BuildRepositoryModuleDatabase --verify` 验证 **99/99** 个模块包的签名、中文元数据和 PDF 手册。具体许可见根目录 [`LICENSE`](../LICENSE) 和 [`Licence.rtf`](../Licence.rtf)。

模块可通过“编辑 → 模块管理器”中的“从仓库加载/从仓库安装”使用，也可下载单个 `.json.zip` 后通过“从文件加载/从文件安装”使用。点击模块名称可打开包含中文 PDF 手册和签名模块包的目录。

作者姓名、版本、类型内部标识和模块 ID 均保留原值；模块名称、功能说明、参数说明和 `Readme.pdf` 均为中文。私钥不存放在本仓库中，信任公钥及签名验证方法见 [docs/模块本地化与签名.md](../docs/模块本地化与签名.md)。

## 模块类型说明

| 内部类型 | 中文名称 | 数量 |
| --- | --- | ---: |
| `FileType` | 文件类型 | 6 |
| `LoadFile` | 加载文件 | 3 |
| `Transformer` | 转换器 | 1 |
| `FurtherTransformation` | 进一步转换 | 29 |
| `Coordinate` | 坐标 | 3 |
| `Plotting` | 绘图操作 | 21 |
| `SelectionAction` | 选择操作 | 8 |
| `Action` | 操作 | 10 |
| `MenuAction` | 菜单操作 | 18 |

仓库结构和开发说明见 [docs/模块目录.md](../docs/模块目录.md) 与 [docs/模块开发.md](../docs/模块开发.md)。

## 现有模块

| 模块 | 版本 | 作者 | 中文说明 | 类型 | 模块 ID |
| --- | --- | --- | --- | --- | --- |
| [添加属性](afb64d72-971d-4780-8dbb-a7d9248da30b) | 1.0.1 | Giorgio Bianchini | 添加或更改节点属性的值。 | `FurtherTransformation` | `afb64d72-971d-4780-8dbb-a7d9248da30b` |
| [添加属性](f71a5e60-5e40-4a5e-9795-e5259fb283ab) | 1.1.2 | Giorgio Bianchini | 根据附件添加属性。 | `FurtherTransformation` | `f71a5e60-5e40-4a5e-9795-e5259fb283ab` |
| [添加索引](d46f9715-7453-4d3a-a498-caf69e7808bc) | 1.0.0 | Giorgio Bianchini | 将每个叶端的索引作为属性添加到树中。 | `FurtherTransformation` | `d46f9715-7453-4d3a-a498-caf69e7808bc` |
| [打开文件（高级）](98804064-922f-4395-8a96-216d4b3ff259) | 1.0.0 | Giorgio Bianchini | 打开树文件，并指定用于读取和加载文件的模块。 | `MenuAction` | `98804064-922f-4395-8a96-216d4b3ff259` |
| [年龄分布时间线](b93f8a2b-8731-4658-92f5-bb80af7292a8) | 1.1.1 | Giorgio Bianchini | 在时间轴上绘制年龄分布。 | `Plotting` | `b93f8a2b-8731-4658-92f5-bb80af7292a8` |
| [应用裁剪](6856e046-3553-465a-8b35-c351428120db) | 1.0.0 | Giorgio Bianchini | 添加包含当前视图或所选节点的裁剪区域。 | `MenuAction` | `6856e046-3553-465a-8b35-c351428120db` |
| [应用进一步转换](9b49587c-3d02-4fbe-859f-feed56dca92d) | 1.0.1 | Giorgio Bianchini | 应用进一步转换模块执行的操作。 | `MenuAction` | `9b49587c-3d02-4fbe-859f-feed56dca92d` |
| [将模块应用到其他树](bb4eb8d4-1925-4f08-8881-c8dd6531e5c4) | 1.1.0 | Giorgio Bianchini | 将当前启用的模块应用到另一棵树。 | `MenuAction` | `bb4eb8d4-1925-4f08-8881-c8dd6531e5c4` |
| [将模块应用到其他树（命令行）](7476c9e4-05b1-4a92-8d36-aa878d22cceb) | 1.0.0 | Giorgio Bianchini | 将当前启用的模块应用到另一棵树。 | `Action` | `7476c9e4-05b1-4a92-8d36-aa878d22cceb` |
| [应用转换器操作](cdd01933-9e17-438a-ae45-57178e3d30cd) | 1.0.1 | Giorgio Bianchini | 应用转换器模块执行的操作。 | `MenuAction` | `cdd01933-9e17-438a-ae45-57178e3d30cd` |
| [二进制树文件](8ccec519-3d83-4617-824f-dd474c88bdea) | 1.0.0 | Giorgio Bianchini | 打开包含一棵或多棵树的二进制树格式文件。<br>即使打开超大文件也很安全。 | `FileType` | `8ccec519-3d83-4617-824f-dd474c88bdea` |
| [分支](7c767b07-71be-48b2-8753-b27f3e973570) | 1.2.1 | Giorgio Bianchini | 以线条绘制树的分支。 | `Plotting` | `7c767b07-71be-48b2-8753-b27f3e973570` |
| [分支延伸](fb385719-b376-49b0-8e99-aab7cf641966) | 1.1.1 | Giorgio Bianchini | 延伸末端分支。 | `Plotting` | `fb385719-b376-49b0-8e99-aab7cf641966` |
| [分支分数样式](10bbbbe1-c634-4582-9073-11f067a54081) | 1.1.3 | Giorgio Bianchini | 设置绘图操作，以使用分支颜色显示节点分数。 | `Action` | `10bbbbe1-c634-4582-9073-11f067a54081` |
| [卡通化节点](0c3400fd-8872-4395-83bc-a5dc5f4967fe) | 1.0.0 | Giorgio Bianchini | 标记节点，使其显示为“卡通”形状。 | `FurtherTransformation` | `0c3400fd-8872-4395-83bc-a5dc5f4967fe` |
| [所选节点卡通化](6c340923-e3d1-4646-a673-6b542a05275b) | 1.0.2 | Giorgio Bianchini | 标记所选节点，使其显示为“卡通”形状。 | `SelectionAction` | `6c340923-e3d1-4646-a673-6b542a05275b` |
| [更改属性](8de06406-68e4-4bd8-97eb-2185a0dd1127) | 1.0.1 | Giorgio Bianchini | 更改已有属性的值。 | `FurtherTransformation` | `8de06406-68e4-4bd8-97eb-2185a0dd1127` |
| [圆形坐标](92aac276-3af7-4506-a263-7220e0df5797) | 1.1.0 | Giorgio Bianchini | 计算圆形树的坐标。 | `Coordinate` | `92aac276-3af7-4506-a263-7220e0df5797` |
| [圆形树样式](1f3e0b88-c42d-417c-ba14-ba228be086a7) | 1.0.4 | Giorgio Bianchini | 设置绘图操作，将树显示为圆形树。 | `Action` | `1f3e0b88-c42d-417c-ba14-ba228be086a7` |
| [折叠节点](3812314b-e821-4399-abfd-2a929a7a7d80) | 1.0.0 | Giorgio Bianchini | 折叠一个节点。 | `FurtherTransformation` | `3812314b-e821-4399-abfd-2a929a7a7d80` |
| [折叠所选节点](e149aeb6-a019-41e2-8830-e4dc3e0eee43) | 1.0.2 | Giorgio Bianchini | 折叠所选节点。 | `SelectionAction` | `e149aeb6-a019-41e2-8830-e4dc3e0eee43` |
| [颜色选择器](5c99fbfb-a6c6-4e07-915d-670b07d255c8) | 1.0.1 | Giorgio Bianchini | 打开颜色选择器窗口。 | `MenuAction` | `5c99fbfb-a6c6-4e07-915d-670b07d255c8` |
| [比较树](36ca9f8c-25b2-4b2b-aa16-308227788e5d) | 1.0.0 | Giorgio Bianchini | 将一棵树与作为附件加载的另一棵树或已加载的树进行比较。 | `FurtherTransformation` | `36ca9f8c-25b2-4b2b-aa16-308227788e5d` |
| [压缩内存加载器](3174e194-24a5-46f9-9836-b706cf0be326) | 1.0.1 | Giorgio Bianchini | 以压缩格式将树加载到内存中。<br>即使使用大文件也很安全。 | `LoadFile` | `3174e194-24a5-46f9-9836-b706cf0be326` |
| [计算节点年龄](70ea5221-9faf-4792-b428-5fee9aa1a001) | 1.0.0 | Giorgio Bianchini | 计算节点年龄。 | `FurtherTransformation` | `70ea5221-9faf-4792-b428-5fee9aa1a001` |
| [共识树](32914d41-b182-461e-b7c6-5f0263cc1ccd) | 1.0.1 | Giorgio Bianchini | 计算多棵树的共识树（或返回其中一棵）。 | `Transformer` | `32914d41-b182-461e-b7c6-5f0263cc1ccd` |
| [复制所选节点](debd9130-8451-4413-88f0-6357ec817021) | 1.0.2 | Giorgio Bianchini | 将所选节点复制到剪贴板。 | `SelectionAction` | `debd9130-8451-4413-88f0-6357ec817021` |
| [复制所选节点](650a0ef5-5322-4511-ae86-68bd87b47ecd) | 1.0.0 | Giorgio Bianchini | 将所选节点复制到剪贴板。 | `MenuAction` | `650a0ef5-5322-4511-ae86-68bd87b47ecd` |
| [裁剪区域](5a8eb0c8-7139-4583-9e9e-375749a98973) | 1.0.0 | Giorgio Bianchini | 指定要裁剪的绘图区域。 | `Plotting` | `5a8eb0c8-7139-4583-9e9e-375749a98973` |
| [自定义操作脚本](91b732fc-289b-4a91-84ef-b9ee3a89c86b) | 1.0.1 | Giorgio Bianchini | 执行自定义代码。 | `Action` | `91b732fc-289b-4a91-84ef-b9ee3a89c86b` |
| [自定义脚本](a76d00d2-95e0-4274-a77d-1439a013e3d9) | 1.1.0 | Giorgio Bianchini | 执行自定义代码。 | `FurtherTransformation` | `a76d00d2-95e0-4274-a77d-1439a013e3d9` |
| [自定义脚本](cdb74bfb-8a90-48b3-815a-8f908d2a1ff5) | 1.0.1 | Giorgio Bianchini | 执行自定义代码。 | `Plotting` | `cdb74bfb-8a90-48b3-815a-8f908d2a1ff5` |
| [磁盘加载器](71727eb5-550d-435e-8e9b-37606d3b0a4e) | 1.0.1 | Giorgio Bianchini | 按需从磁盘访问树。<br>即使使用超大文件也很安全。<br>如果输入文件不是二进制树格式，将转换为临时文件。 | `LoadFile` | `71727eb5-550d-435e-8e9b-37606d3b0a4e` |
| [绘制图像](a26abc43-1b12-40c9-9e23-bd3de2718829) | 1.1.0 | Giorgio Bianchini | 绘制图像。 | `Plotting` | `a26abc43-1b12-40c9-9e23-bd3de2718829` |
| [导出](d5d75840-4a71-4b81-bfc4-431736792abb) | 1.1.1 | Giorgio Bianchini | 将树图导出为 PDF、SVG、PNG 或 TIFF 图像。 | `MenuAction` | `d5d75840-4a71-4b81-bfc4-431736792abb` |
| [反馈与问题](f10d9b5b-a9ff-4036-90d5-23f73042fec5) | 1.0.0 | Giorgio Bianchini | 在浏览器中打开 TreeViewer 反馈/问题页面。 | `MenuAction` | `f10d9b5b-a9ff-4036-90d5-23f73042fec5` |
| [组标签](7ef15916-4383-4ee7-b4bd-bd44a7be1849) | 1.2.2 | Giorgio Bianchini | 用标签高亮单系群。 | `Plotting` | `7ef15916-4383-4ee7-b4bd-bd44a7be1849` |
| [高亮](28e76a57-6930-4c49-974c-639c104dc4ba) | 1.0.0 | Giorgio Bianchini | 根据属性值高亮树中的多个节点。 | `Plotting` | `28e76a57-6930-4c49-974c-639c104dc4ba` |
| [高亮节点](64769664-d163-4fce-b7ba-18fd9445fcfb) | 1.0.0 | Giorgio Bianchini | 高亮树中的一个节点。 | `Plotting` | `64769664-d163-4fce-b7ba-18fd9445fcfb` |
| [高亮所选节点](5bf2292f-cff3-4aa8-9c15-e881d426cba6) | 1.0.1 | Giorgio Bianchini | 在绘图中高亮所选节点。 | `SelectionAction` | `5bf2292f-cff3-4aa8-9c15-e881d426cba6` |
| [标签](ac496677-2650-4d92-8646-0812918bab03) | 1.4.1 | Giorgio Bianchini | 在节点、叶端或分支上绘制标签。 | `Plotting` | `ac496677-2650-4d92-8646-0812918bab03` |
| [套索选择](a04dcde8-75e2-43b5-a45b-e78ec8fd1ab6) | 1.1.2 | Giorgio Bianchini | 从树中选择叶端。 | `Action` | `a04dcde8-75e2-43b5-a45b-e78ec8fd1ab6` |
| [套索选择（菜单操作）](b4411c95-e615-4fa9-80c1-d01c84cf8a54) | 1.0.0 | Giorgio Bianchini | 从树中选择叶端。 | `MenuAction` | `b4411c95-e615-4fa9-80c1-d01c84cf8a54` |
| [图例](06888353-e930-4d08-ab24-5727bced8cd6) | 1.0.0 | Giorgio Bianchini | 绘制 Markdown 图例。 | `Plotting` | `06888353-e930-4d08-ab24-5727bced8cd6` |
| [线性变换](50a98b43-6e92-4499-a81e-4f9609b47e7b) | 1.0.0 | Giorgio Bianchini | 对数值属性应用线性变换。 | `FurtherTransformation` | `50a98b43-6e92-4499-a81e-4f9609b47e7b` |
| [内存加载器](a22ff194-c486-4215-a4bf-7a006d6f88fa) | 1.0.2 | Giorgio Bianchini | 将文件中的所有树加载到内存中。<br>超大文件可能导致程序内存不足。 | `LoadFile` | `a22ff194-c486-4215-a4bf-7a006d6f88fa` |
| [NCBI ASN.1](27d3b548-0bfe-4c8d-99f6-e8111a20f019) | 1.0.0 | Giorgio Bianchini | 打开包含 NCBI ASN.1 文本或二进制格式树的文件。 | `FileType` | `27d3b548-0bfe-4c8d-99f6-e8111a20f019` |
| [Newick](79dfb9b2-ff10-4ed9-aa74-f7b3ae93c3d2) | 1.0.1 | Giorgio Bianchini | 打开包含一棵或多棵树的 Newick（含属性）格式文件。<br>即使打开超大文件也很安全。 | `FileType` | `79dfb9b2-ff10-4ed9-aa74-f7b3ae93c3d2` |
| [新建树](36a54db0-4e24-4786-8b84-ad4e188c3285) | 1.0.2 | Giorgio Bianchini | 创建新的随机树，或根据序列比对构建树。 | `MenuAction` | `36a54db0-4e24-4786-8b84-ad4e188c3285` |
| [NEXUS](31fdfc2f-1921-432e-bb47-51362dd4fabb) | 1.0.0 | Giorgio Bianchini | 打开 NEXUS 格式文件，读取“Trees”块中的树和“TreeViewer”块中的模块信息。<br>即使打开超大文件也很安全。 | `FileType` | `31fdfc2f-1921-432e-bb47-51362dd4fabb` |
| [节点条形图](319e8f63-d6c9-4dac-9419-0b621dcd5f23) | 1.0.4 | Giorgio Bianchini | 绘制节点条形图。 | `Plotting` | `319e8f63-d6c9-4dac-9419-0b621dcd5f23` |
| [节点形状](7434420a-1afd-46ee-aeea-75ed8a5eeada) | 1.1.1 | Giorgio Bianchini | 在节点、叶端或分支上绘制形状。 | `Plotting` | `7434420a-1afd-46ee-aeea-75ed8a5eeada` |
| [节点状态](0512b822-044d-4c13-b3bb-bca494c51daa) | 1.3.0 | Giorgio Bianchini | 根据属性绘制节点状态。 | `Plotting` | `0512b822-044d-4c13-b3bb-bca494c51daa` |
| [在线手册](bc943abb-66d9-4425-be78-6ff7fb4148f0) | 1.0.1 | Giorgio Bianchini | 在浏览器中打开 TreeViewer 手册主页。 | `MenuAction` | `bc943abb-66d9-4425-be78-6ff7fb4148f0` |
| [打开文件](078318bc-907f-4ada-b1e5-171799957b2a) | 1.0.0 | Giorgio Bianchini | 打开树文件。 | `MenuAction` | `078318bc-907f-4ada-b1e5-171799957b2a` |
| [解析年龄分布](15c955ce-bd4c-4a96-8cd3-b48d37aafc4c) | 1.0.0 | Giorgio Bianchini | 从节点属性解析节点年龄分布。 | `FurtherTransformation` | `15c955ce-bd4c-4a96-8cd3-b48d37aafc4c` |
| [解析节点状态](716b55a3-02d9-4007-a830-8326d407b24c) | 2.1.3 | Giorgio Bianchini | 从附件加载节点状态数据。 | `FurtherTransformation` | `716b55a3-02d9-4007-a830-8326d407b24c` |
| [粘贴树](a916ad8e-2f22-439f-b764-8beb54673f7d) | 1.0.1 | Giorgio Bianchini | 从剪贴板加载树。 | `MenuAction` | `a916ad8e-2f22-439f-b764-8beb54673f7d` |
| [年龄分布](5dbe1f3c-dbea-49b3-8f04-f319aefca534) | 1.2.1 | Giorgio Bianchini | 绘制节点年龄分布。 | `Plotting` | `5dbe1f3c-dbea-49b3-8f04-f319aefca534` |
| [绘制比对](ea7e246b-e93f-4d0d-a67a-88af05479b48) | 1.1.2 | Giorgio Bianchini | 将比对绘图添加到树中。 | `Plotting` | `ea7e246b-e93f-4d0d-a67a-88af05479b48` |
| [节点多叉化](19d9a555-07e6-4dac-afc1-d5ffcef35f76) | 1.0.1 | Giorgio Bianchini | 将节点多叉化。 | `FurtherTransformation` | `19d9a555-07e6-4dac-afc1-d5ffcef35f76` |
| [所选节点多叉化](8202afa4-c9a6-47ac-98d5-dd0190c23f63) | 1.1.2 | Giorgio Bianchini | 将所选节点多叉化。 | `SelectionAction` | `8202afa4-c9a6-47ac-98d5-dd0190c23f63` |
| [传播属性](85eee26d-29b6-4470-8184-f42ebe9a2567) | 1.0.2 | Giorgio Bianchini | 在树上传播属性。 | `FurtherTransformation` | `85eee26d-29b6-4470-8184-f42ebe9a2567` |
| [剪枝并重新嫁接](bab85a0b-90e0-4859-b031-40891293c7d7) | 1.0.0 | Giorgio Bianchini | 剪除子树，并将其重新嫁接到树上的另一位置。 | `FurtherTransformation` | `bab85a0b-90e0-4859-b031-40891293c7d7` |
| [剪除节点](ffc97742-4cf5-44ef-81aa-d5b51708a003) | 1.3.1 | Giorgio Bianchini | 从树中剪除节点。 | `FurtherTransformation` | `ffc97742-4cf5-44ef-81aa-d5b51708a003` |
| [剪除所选节点](f8abf1cd-d79f-403b-b0f2-4bb1412839ff) | 1.0.4 | Giorgio Bianchini | 从树中剪除所选节点。 | `SelectionAction` | `f8abf1cd-d79f-403b-b0f2-4bb1412839ff` |
| [径向](95b61284-b870-48b9-b51c-3276f7d89df1) | 1.1.2 | Giorgio Bianchini | 计算径向树的坐标。 | `Coordinate` | `95b61284-b870-48b9-b51c-3276f7d89df1` |
| [矩形绘制](34e1a627-7b6a-4c0f-80d9-795eea245e1e) | 1.1.0 | Giorgio Bianchini | 在图中绘制矩形。 | `Plotting` | `34e1a627-7b6a-4c0f-80d9-795eea245e1e` |
| [矩形坐标](68e25ec6-5911-4741-8547-317597e1b792) | 1.1.2 | Giorgio Bianchini | 计算矩形树的坐标。 | `Coordinate` | `68e25ec6-5911-4741-8547-317597e1b792` |
| [重做](8a2c7de0-58c5-4a85-9a0d-d11ce9844139) | 1.0.0 | Giorgio Bianchini | 重做操作。 | `MenuAction` | `8a2c7de0-58c5-4a85-9a0d-d11ce9844139` |
| [替换属性](f17160ad-0462-449a-8a57-e1af775c92ba) | 1.0.4 | Giorgio Bianchini | 更改符合指定条件的节点属性值。 | `FurtherTransformation` | `f17160ad-0462-449a-8a57-e1af775c92ba` |
| [重新定根](c6f96861-11c0-4853-9738-6a90cc81d660) | 1.1.2 | Giorgio Bianchini | 使用指定的外群重新定根。 | `FurtherTransformation` | `c6f96861-11c0-4853-9738-6a90cc81d660` |
| [以所选节点为根](77f387fb-c843-4164-aed2-bd5b8f325809) | 1.1.2 | Giorgio Bianchini | 使用所选节点作为外群重新定根。 | `SelectionAction` | `77f387fb-c843-4164-aed2-bd5b8f325809` |
| [重塑树形](aaf3a3f5-d4d9-41c8-bd30-d99e061f28cf) | 1.0.1 | Giorgio Bianchini | 更改坐标模块，并设置绘图操作以特定样式显示树。 | `Action` | `aaf3a3f5-d4d9-41c8-bd30-d99e061f28cf` |
| [消解多叉](45e08b70-0852-4141-ac67-8c8cd574926d) | 1.0.0 | Giorgio Bianchini | 消解树中的多叉。 | `FurtherTransformation` | `45e08b70-0852-4141-ac67-8c8cd574926d` |
| [RevBayes 追踪文件](89f05f57-dc57-4cc4-bace-84e52c201769) | 1.0.0 | Giorgio Bianchini | 打开由 RevBayes 生成的树追踪文件。<br>即使打开超大文件也很安全。 | `FileType` | `89f05f57-dc57-4cc4-bace-84e52c201769` |
| [有根树样式](e56b8297-4417-4494-9369-cbe9e5d25397) | 1.0.4 | Giorgio Bianchini | 设置绘图操作，将树显示为有根树。 | `Action` | `e56b8297-4417-4494-9369-cbe9e5d25397` |
| [保存树](a8f25c08-4935-4fd5-80ea-1d29ada66f1e) | 1.2.0 | Giorgio Bianchini | 保存树文件。 | `MenuAction` | `a8f25c08-4935-4fd5-80ea-1d29ada66f1e` |
| [比例轴](aeacf625-90cf-41a5-8d10-c37c75aaa2b1) | 1.1.0 | Giorgio Bianchini | 绘制比例轴。 | `Plotting` | `aeacf625-90cf-41a5-8d10-c37c75aaa2b1` |
| [比例尺](195bdabf-c5cf-4daf-992f-7a86a600beec) | 1.0.0 | Giorgio Bianchini | 绘制比例尺。 | `Plotting` | `195bdabf-c5cf-4daf-992f-7a86a600beec` |
| [缩放树](d064aea6-6b43-4bd3-8cea-e72b4feb1142) | 1.0.0 | Giorgio Bianchini | 按指定因子缩放树中的所有分支长度。 | `FurtherTransformation` | `d064aea6-6b43-4bd3-8cea-e72b4feb1142` |
| [搜索](5f3a7147-f706-43dc-9f57-18ade0c7b15d) | 1.0.4 | Giorgio Bianchini | 搜索树中的节点。 | `Action` | `5f3a7147-f706-43dc-9f57-18ade0c7b15d` |
| [选择根节点](c0459ddc-8d6b-4614-bc8f-c824d63959f6) | 1.0.0 | Giorgio Bianchini | 选择树的根节点。 | `MenuAction` | `c0459ddc-8d6b-4614-bc8f-c824d63959f6` |
| [设置年龄分布](a1ccf05a-cf3c-4ca4-83be-af56f501c2a6) | 1.0.2 | Giorgio Bianchini | 计算节点年龄分布。 | `FurtherTransformation` | `a1ccf05a-cf3c-4ca4-83be-af56f501c2a6` |
| [设置年龄分布（附件）](5d721496-f2fa-48de-ad0d-90ef5d8086aa) | 1.2.0 | Giorgio Bianchini | 根据附件中包含的树计算节点年龄分布。 | `FurtherTransformation` | `5d721496-f2fa-48de-ad0d-90ef5d8086aa` |
| [设置随机性状映射](32858c9d-0247-497f-aeee-03f7bfe24158) | 1.0.2 | Giorgio Bianchini | 解析随机性状映射分析中的信息。 | `FurtherTransformation` | `32858c9d-0247-497f-aeee-03f7bfe24158` |
| [设置随机性状映射（附件）](0e2f5255-2d34-474b-955d-b531ee5ba605) | 1.0.2 | Giorgio Bianchini | 解析附件中包含的随机性状映射分析信息。 | `FurtherTransformation` | `0e2f5255-2d34-474b-955d-b531ee5ba605` |
| [节点排序](8a3e4e83-6c4d-45a8-8737-bff99accd176) | 1.0.0 | Giorgio Bianchini | 按升序或降序排列树中的节点。 | `FurtherTransformation` | `8a3e4e83-6c4d-45a8-8737-bff99accd176` |
| [电子表格编辑器](ca8a7928-100d-4dcc-873d-31d7991976b9) | 1.0.1 | Giorgio Bianchini | 打开电子表格编辑器窗口。 | `Action` | `ca8a7928-100d-4dcc-873d-31d7991976b9` |
| [随机性状映射分支](f7a20f2f-94b2-4331-8bbf-4e0087da6fba) | 1.1.0 | Giorgio Bianchini | 使用随机性状映射分析中的数据绘制分支。 | `Plotting` | `f7a20f2f-94b2-4331-8bbf-4e0087da6fba` |
| [随机性状映射](e760952f-56c1-4192-8dfb-b5d6ec2692d2) | 1.1.4 | Giorgio Bianchini | 打开包含一棵或多棵树的文件，格式由 phytools 的 write.simmap 函数生成（Revell 2012）。<br>即使打开超大文件也很安全。 | `FileType` | `e760952f-56c1-4192-8dfb-b5d6ec2692d2` |
| [树抽样](2b9a5563-4acf-49df-9cbc-46623975081e) | 1.0.0 | Giorgio Bianchini | 从树中移除分类单元，直到保留指定数量的分类单元。 | `FurtherTransformation` | `2b9a5563-4acf-49df-9cbc-46623975081e` |
| [切换子节点顺序](c4c71099-c7dc-44b3-93be-25a79afb1102) | 1.0.0 | Giorgio Bianchini | 切换节点的子节点顺序。 | `FurtherTransformation` | `c4c71099-c7dc-44b3-93be-25a79afb1102` |
| [切换所选节点的子节点顺序](0b27abb2-0d48-40c0-9d1e-cfc7ffb7284c) | 1.0.2 | Giorgio Bianchini | 切换所选节点的子节点顺序。 | `SelectionAction` | `0b27abb2-0d48-40c0-9d1e-cfc7ffb7284c` |
| [文本元素](ebafe997-c220-425a-ae39-06e731de1a07) | 1.1.0 | Giorgio Bianchini | 在绘图上绘制文本元素。 | `Plotting` | `ebafe997-c220-425a-ae39-06e731de1a07` |
| [转换分支长度](f9241a42-c0cb-41a5-a1ee-a68fc339dee8) | 1.0.0 | Giorgio Bianchini | 转换树中的所有分支长度。 | `FurtherTransformation` | `f9241a42-c0cb-41a5-a1ee-a68fc339dee8` |
| [撤销](24093e44-fdb0-427a-b00a-21f24fb95898) | 1.0.0 | Giorgio Bianchini | 撤销上一步操作。 | `MenuAction` | `24093e44-fdb0-427a-b00a-21f24fb95898` |
| [去根](f06dce2a-794b-4897-a154-82f7f44c125d) | 1.0.0 | Giorgio Bianchini | 对树去根。 | `FurtherTransformation` | `f06dce2a-794b-4897-a154-82f7f44c125d` |
| [无根树样式](a99eb0c6-a69d-4785-961a-a0c247e9704d) | 1.0.4 | Giorgio Bianchini | 设置绘图操作，将树显示为无根树。 | `Action` | `a99eb0c6-a69d-4785-961a-a0c247e9704d` |
