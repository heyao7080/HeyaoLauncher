# Heyao Launcher 定制说明

本文记录 Heyao Launcher 相对 PCL CE 上游做了哪些改动、为什么改、以及如何合并上游更新。方便以后维护时快速定位。

## 1. 代码基座

| 项目 | 来源 | 说明 |
| --- | --- | --- |
| PCL CE | `https://github.com/PCL-Community/PCL-CE`（`dev` 分支，2026-12-05 快照） | 实际编译基座，C# / Avalonia / .NET 10，版本 2.15.1 |
| PCL2 | `https://github.com/Meloong-Git/PCL`（`main` 分支快照） | 仅作参考，VB.NET / WPF，仓库只包含 PCL 的部分源码 |

选择 PCL CE 作为基座的原因：它是 PCL2 的 C# 社区续作，代码完整、可跨平台构建，且仍在活跃维护。PCL2 的公开仓库主要用于参考 UI/行为，不参与编译。

## 2. 全局批量替换

在 `src/HeyaoLauncher` 的文本文件（`.cs` / `.axaml` / `.csproj` / `.json` / `.md` / `.manifest` / `.sh`）中执行了以下替换：

```text
avares://PCL.Launcher/            -> avares://HeyaoLauncher/
Plain Craft Launcher Community Edition -> Heyao Launcher
PCL CE                            -> Heyao Launcher
```

随后把加密相关的常量改回原值，避免破坏已有账户数据格式：

```text
Heyao Launcher Encryption Key -> PCL CE Encryption Key
Heyao Launcher UserKey v3     -> PCL CE UserKey v3
```

> 说明：`PCL.Launcher.Core`、`PCL.Core` 等程序集名没有改，只把入口程序集改成了 `HeyaoLauncher`。`RootNamespace` 仍是 `PCL`，所以 `x:Class` / 命名空间完全不用动。

## 3. 逐文件改动

### 3.1 程序集与元数据

| 文件 | 改动 |
| --- | --- |
| `PCL.Launcher/PCL.Launcher.csproj` | `AssemblyName` → `HeyaoLauncher`；`AssemblyTitle` / `Product` / `Company` / `Copyright` / `Description` 改为 Heyao；版本 2.15.1 → 1.0.0 |
| `PCL.Launcher/app.manifest` | `assemblyIdentity name` → `HeyaoLauncher.app` |
| `PCL.Launcher/Resources/metadata.json` | `name` → Heyao Launcher；`version.base` → 1.0.0；`version.upstream` → 2.15.1；`code` → 1 |
| `PCL.Launcher.Core/AssemblyInfo.cs` | 增加 `InternalsVisibleTo("HeyaoLauncher")`（否则 UI 层访问 Core 的 internal 类型会编译失败） |

### 3.2 品牌与界面

| 文件 | 改动 |
| --- | --- |
| `PCL.Launcher/Views/MainWindow.axaml` | 窗口 `Title` → `Heyao Launcher` |
| `PCL.Launcher/Views/Shell/TitleBar.axaml.cs` | 始终隐藏 PCL CE 的“CE”角标；标题默认使用文字模式 |
| `PCL.Core/App/Config.cs` | 默认标题类型 `LauncherTitleType.Text`，默认文字 `Heyao Launcher` |
| `PCL.Launcher/Views/Pages/Launch/PageLaunchRight.axaml.cs` | 隐藏启动页的“PCL CE 社区提示”卡片 |
| `PCL.Launcher/Assets/Images/icon.png`、`icon.ico`、`icon-mac.png`、`icon.svg` | 替换为自绘 H 图标 |
| `PCL.Localization/Languages/zh-CN.axaml` 等 4 个语言文件 | 产品名、关于页署名、版本信息、版权说明等文案调整 |

图标由 `tools/make_icon.py`（Pillow）生成，输出在 `build-assets/`，再复制到 `Assets/Images/`。修改颜色或字母只需改脚本后重新运行。

### 3.3 数据与单实例隔离

| 文件 | 改动 |
| --- | --- |
| `PCL.Core/App/Paths.cs` | `PCLCE` → `HeyaoLauncher`（`%APPDATA%`、`%LOCALAPPDATA%`、`%TEMP%` 下的目录名）；旧目录名同步改为 `.HeyaoLauncher` |
| `PCL.Core/App/Essentials/RpcService.cs` | RPC 管道前缀 `PCLCE_RPC` → `HeyaoLauncher_RPC` |
| `PCL.Core/App/Config.cs` | 启动参数 `${launcher_name}` 默认值 → `HeyaoLauncher` |
| `PCL.Launcher.Core/Launch/ArgumentsGame.cs` | `${launcher_name}` 回退值 → `HeyaoLauncher` |

便携模式的数据目录仍是 exe 同级的 `PCL` 文件夹（大量实例级逻辑依赖这个路径，未改）。它与上游同名但位于不同的 exe 目录，因此不会冲突。

### 3.4 关闭在线更新

| 文件 | 改动 |
| --- | --- |
| `PCL.Launcher.Core/Updates/UpdateManager.cs` | `GetVersionStatus()` 恒返回 `Latest`；`UpdateStart()` 只提示“手动更新”后返回；`LoadOnlineInfo()` / `ScheduleBasedOnConfig()` 不再请求更新与公告服务器；`ShowCeAnnounce()` 置空 |
| `PCL.Core/App/Config.cs` | 默认 `UpdateMode = Disable` |

这样即使误点“检查更新”，也不会下载或替换程序文件，更不会把启动器换回 PCL CE。

### 3.5 关于页

| 文件 | 改动 |
| --- | --- |
| `PCL.Launcher/ViewModels/Setup/PageSetupAboutViewModel.cs` | 版本信息支持 `%UPSTREAM%` 占位符 |
| `PCL.Localization/Languages/*.axaml` | `Setup.About.Version.Info` 显示“Heyao Launcher x.y.z（基于 PCL CE 2.15.1）”；`Community.Info` 明确写出 PCL CE 社区是上游；保留龙腾猫跃与 PCL Community 署名 |

### 3.6 解除 Minecraft 下载的地区限制

| 文件 | 改动 |
| --- | --- |
| `PCL.Launcher/UI/Bridges/RestrictedFeaturesBridge.cs` | `_Assess()` 直接返回 `RegionClassification.Other`，不再根据“时区 + 系统地区”拦截下载 |
| `PCL.Launcher.Core/Launch/Core.cs`、`McInstallPipeline.cs` 等 | 无需改动；这些位置只调用 `RestrictedFeatures.Check(...)`，判定放开后自然放行 |

上游逻辑（保留在 `PCL.Core/App/Region/RegionPolicy.cs`，仅作参考）：当系统时区为中国大陆且系统地区为 CN 时，禁止 `minecraft-install`、`minecraft-client-save`、`modpack-install` 等操作，并提示“Minecraft 下载、补全与整合包安装功能在你所在的国家或地区不可用”。

### 3.7 联机大厅的位置

| 文件 | 改动 |
| --- | --- |
| `PCL.Launcher/Navigation/SubPageIds.cs` | 新增 `ToolsLobby`（早期版本还曾用过 `SetupLobby`） |
| `PCL.Launcher/Navigation/Catalog/ToolsPageModule.cs` | “工具”页的“工具”分组中挂载 `PageToolsGameLink`（联机大厅），位于“联机设置”之后 |
| `PCL.Launcher/Navigation/Catalog/SetupPageModule.cs` | 早期曾把大厅放这里；1.0.3 整体互换后已移除 |
| `PCL.Localization/Languages/*.axaml` | 新增 `Setup.Left.Item.Lobby`（联机大厅 / Lobby），并把原“联机”改名为“联机设置” |

大厅页面本身（`PageToolsGameLink`）始终是同一个控件，没有复制第二份；1.0.3 的“工具 / 设置内容整体互换”把它最终放回 **工具 → 联机大厅**。

### 3.8 内置 Natayark / 微软登录 / 大厅服务器配置

上游通过 CI 在构建时注入 OAuth 客户端与大厅地址；本地构建不注入时会出现：

- `Microsoft OAuth client id is not configured.`
- `Naid 登录失败`
- `无法从任何联机大厅服务器获取公告`

处理方式：

| 文件 | 改动 |
| --- | --- |
| `PCL.Core/App/Secrets.cs` | 公开仓库版本**不内置任何默认值**：`MS_CLIENT_ID`、`CURSEFORGE_API_KEY`、`NAID_CLIENT_ID`、`NAID_CLIENT_SECRET` 默认空串，构建时用 `PCL_*` 环境变量注入；本地个人构建可自行填入 |
| `PCL.Core/Link/Natayark/NatayarkProfileManager.cs` | 改用 `Secrets.NatayarkClientId` / `Secrets.NatayarkClientSecret`，确保默认值生效 |

> 这些值是 OAuth 公共客户端配置，官方发行版把它们编译在每个用户的程序里。本项目仅作个人使用；如果要公开分发，建议替换为你自己注册的客户端配置，或删除默认值改为环境变量注入。

### 3.9 遥测与“更新重启”残留

| 文件 | 改动 |
| --- | --- |
| `PCL.Core/App/Essentials/TelemetryService.cs` | `_StartAsync` 直接返回，不初始化 Sentry、不上报设备环境，避免弹出“未找到 Sentry DSN” |
| `PCL.Launcher/Views/Shell/ExtraButtonsPanel.cs` | “重启以应用软件更新”按钮初始隐藏，`ShowUpdateRestartButton` 置空 |
| `PCL.Core.SourceGenerators/LifecycleScopeGenerator.cs` | 依赖注入失败从 `Warn` 降为 `Trace`，避免主界面出现 `Dependency injection failed` 提示 |

### 3.10 工具 / 设置内容整体互换（1.0.3）

| 文件 | 改动 |
| --- | --- |
| `PCL.Launcher/Navigation/Catalog/ToolsPageModule.cs` | 改为承载原设置页的全部子页：`ToolsLaunch`、`ToolsJava`、`ToolsGameManage`、`ToolsGameLink`、`ToolsLobby`、`ToolsUi`、`ToolsLauncherLanguage`、`ToolsLauncherMisc`；分组为 游戏 / 工具 / 启动器 |
| `PCL.Launcher/Navigation/Catalog/SetupPageModule.cs` | 改为承载原工具页的全部子页：`SetupTest`（工具箱）与 `SetupAbout`、`SetupUpdate`、`SetupFeedback`、`SetupLog`；分组为 工具箱 / 关于 |
| `PCL.Launcher/Navigation/SubPageIds.cs` | 新增 `ToolsLaunch` 等设置子页 ID 与 `SetupTest`；`SetupAbout` 等旧 ID 复用 |
| `PCL.Launcher/Views/Pages/Tools/ToolsPageHost.cs` | 增加 `AttachPageProvider`，让左栏可以获取右栏页面 |
| `PCL.Launcher/Views/Pages/Tools/PageToolsLeft.axaml.cs` | 补上“刷新 / 初始化”支持（设置页原本有 reset 按钮），默认选中 `ToolsLaunch` |
| `PCL.Launcher/PlatformShellIntegration.cs` | 跳转列表“关于”改为 `SetupAbout` |
| `PCL.Launcher/UI/FeedbackUiService.cs`、`UI/UiInteraction.cs` | 更新/反馈跳转改为 `SetupUpdate` / `SetupFeedback` |

最终布局：

- 顶部标签：**启动 → 下载 → 工具 → 设置**
- **工具**：游戏（启动、Java、管理、联机设置、联机大厅）、启动器（个性化、语言、杂项）
- **设置**：工具箱、关于（软件信息、软件更新、反馈、查看日志）

### 3.11 启动画面（Logo）

| 文件 | 改动 |
| --- | --- |
| `PCL.Launcher/Views/Shell/SplashWindow.axaml`、`SplashWindow.axaml.cs` | 新增无边框启动画面窗口：H Logo、产品名、版本号与底部渐变条；亮 / 暗主题两套配色 |
| `PCL.Launcher/Views/Shell/SplashScreen.cs` | 新增启动画面控制：显示、兜底超时、与主窗体交叉淡出 |
| `PCL.Launcher/App.axaml.cs` | `OnFrameworkInitializationCompleted` 中把 `SplashScreen.Show()` 排到消息循环第一轮，并把 `host.Attach()`（会同步创建主窗体）延后 `SplashScreen.MainWindowDelay` |

实现要点（改这里之前务必先读）：

- 主窗体构造约需 1.4–3 s，且**同步占用 UI 线程**。Avalonia 的窗口只有消息循环跑起来之后才会渲染，因此在 `OnFrameworkInitializationCompleted` 里直接 `Show()` 启动画面，只会留下一块未绘制的空白窗口。
- 现在的顺序是：`base.OnFrameworkInitializationCompleted()` → `Dispatcher.Post(SplashScreen.Show, Send)` → 180 ms 后 `host.Attach()`。第一轮循环里先显示启动画面，渲染任务紧随其后完成，主窗体随后才开始阻塞式初始化。
- 关闭由 `LifecycleState.WindowCreated` 触发：延迟 140 ms 后淡出 180 ms，与主窗体的进场动画交叉过渡；另有 40 s 兜底，防止主窗体异常时启动画面一直挡在前面。
- 启动画面不进入页面导航与弹窗栈，也不影响单实例、命令行（`StartupCommandHandler` 提前返回）等路径。

### 3.12 新版本游戏语言自动设为中文（修复“新版本启动是英文”）

| 文件 | 改动 |
| --- | --- |
| `PCL.Core/IO/Ini.cs` | 写入编码由 `Encoding.UTF8`（带 BOM）改为 `new UTF8Encoding(false)`（无 BOM） |
| `PCL.Launcher.Core/Launch/Run.cs` | `_ApplyLanguageSettings`：空的 `saves` 文件夹算“没有存档”；实例首次启动（`States.Instance.LaunchCount <= 0`）强制使用启动器语言；检测到 `options.txt` 带 BOM 时强制重写 |

问题现象：下载新版本后第一次启动，游戏界面是英文；之后再启动也一直是英文。

根因：`Ini.Write` 用 `Encoding.UTF8` 写 `options.txt`，.NET 会写出 BOM（`EF BB BF`）。Minecraft 读取 `options.txt` 时**不会跳过 BOM**，第一行的键名变成 `"\uFEFFlang"`，于是 `lang` 被当成未知键忽略，游戏回退英文并在退出/改设置时把 `lang:en_us` 写回文件。之后启动器读到 `en_us`，又因为实例里已经有 `saves` 文件夹而判定“用户自己选的语言”，于是不再修改——英文被永久固定。

修复后的行为：

- 首次启动任何新下载的版本 / 新装的整合包：强制把语言写成启动器语言（中文环境即 `zh_cn`，老版本按 `_ShouldUseLegacyMinecraftLanguageCode` 写成 `zh_CN` 或 `none`）。
- 写出的 `options.txt` 不再带 BOM；历史遗留的带 BOM 文件会在下次启动时自动重写修复。
- 已经玩过（有真实存档）的实例仍尊重游戏内语言设置，不会被每次启动覆盖。

### 3.13 加载器卡片点击卡顿（Fabric / Forge / NeoForge / LabyMod / OptiFine）

| 文件 | 改动 |
| --- | --- |
| `PCL.Launcher/Views/Pages/Download/InstallLoaderSelector.cs` | 版本行改为“工厂排队 + 分批生成”：展开卡片时只同步生成前 `ImmediateRowCount`（24）行，其余每批 `DeferredRowBatchSize`（24）行在 `DispatcherPriority.Background` 补齐；每次重建递增 `CardState.BodyBuildToken`，让未完成的旧批次自动失效。`CanExpand` 在版本列表仍在获取时也返回 true，卡片内先显示“加载中”，列表到达后由订阅自动刷新 |

原因：

- 卡片展开前会**同步**生成该加载器的全部版本行。Fabric 有数百个 loader 版本，NeoForge / Forge / OptiFine 也有几十个，一次点击要创建几百个 `MyListItem`（图标、悬停按钮、本地化绑定），UI 线程被占满，表现为点一下卡住。
- 版本列表还在获取时 `GetCardError` 返回“正在获取…”，`CanExpand` 为 false，`PreviewSwap` 里直接 `handled = true`，点击被静默吞掉，表现为“点了没反应、过一会儿才行”。

现在点击立即响应，长列表在随后的渲染帧里继续填充。日志中可以直接看到同步耗时：

```text
[DBG] [UI] 加载器卡片 Fabric 展开：共 412 行，同步生成 24 行，耗时 9 ms
```

要调整手感就改 `ImmediateRowCount` / `DeferredRowBatchSize`（前者越大首屏越完整、单次同步越久）。

### 3.14 加载器卡片重建缓存与 LabyMod 目录链接（无管理员权限）

| 文件 | 改动 |
| --- | --- |
| `PCL.Launcher/Views/Pages/Download/InstallLoaderSelector.cs` | `CardState.RowsDirty`：选择 / 加载器状态 / 游戏版本变化时才重建版本行，重复展开直接复用；增量补行改为每帧 ≤ 12 ms 的时间预算 |
| `PCL.Core/IO/Files.Sync.cs` | 新增 `Files.CreateDirectoryLink`：符号链接因权限失败时自动退回目录联接（Junction），仍失败才抛异常 |
| `PCL.Launcher.Core/Minecraft/Library/Net.cs` | `_EnsureLabyModSymlink` 改用 `CreateDirectoryLink`，两种链接都失败时复制文件夹，不再让整个 LabyMod 安装直接失败 |

日志表现（修复前）：

```text
System.IO.IOException: 客户端没有所需的特权。 : '...\26.3-LabyMod_50.7_Production\labymod-neo'
   at Interop.Kernel32.CreateSymbolicLink(...)
   at PCL.Libraries._EnsureLabyModSymlink(McInstance mcInstance)
[Loader] 分析缺失支持库文件 状态改变：Failed
```

原因：创建符号链接需要 `SeCreateSymbolicLinkPrivilege`（管理员或 Windows 开发者模式），普通用户没有该权限。目录联接（`mklink /J`）在 NTFS 上不需要任何权限，因此作为首选回退方案；非 NTFS / 网络盘等极端情况下再退回复制。

### 3.15 软件更新页：只留“前往发布页手动下载”（去掉 Mirror 酱 CDK）

| 文件 | 改动 |
| --- | --- |
| `PCL.Launcher/Views/Pages/Setup/PageSetupUpdate.axaml`(.cs) | 整页重写：只显示当前版本、固定提示与“打开下载页”按钮；删掉更新通道 / 自动更新设置 / Mirror 酱 CDK 三行 |
| `PCL.Launcher/ViewModels/Setup/PageSetupUpdateViewModel.cs` | 去掉通道切换、更新模式、CDK、检查更新与进度轮询，只保留 `CurrentVersionText` 与固定提示 |
| `PCL.Launcher/Composition/LauncherServiceRegistration.cs` | `IUpdatePolicy` 在所有平台统一注册为 `ManualUpdatePolicy`（`SupportsInAppUpdate = false`） |
| `PCL.Launcher.Core/Updates/UpdateUi.cs`、`PCL.Launcher/UI/UiInteraction.cs` | 删除不再使用的 `UpdateSetupButton` |
| `PCL.Localization/Languages/*.axaml` | 删除 `Setup.Update.MirrorChyanCdk.*` 三个键 |

为什么：个人构建是单文件自包含发布，升级方式为“下载整个 zip 手动替换”，应用内安装永远不可能成功；原页面却仍会连上游 PCL CE 的更新源、把 PCL CE 的版本当作“新版本”展示，点“下载并安装”也只会弹一句提示。现在页面固定显示：

> 当前平台暂不支持应用内安装更新，请前往发布页手动下载。

按钮打开 `https://github.com/heyao7080/HeyaoLauncher/releases/latest`（原先错误地指向 `PCL-Community/PCL2-CE` 的发布页）。

### 3.16 单例锁按数据目录隔离（不同文件夹的多版本可同时运行）

| 文件 | 改动 |
| --- | --- |
| `PCL.Core/App/Essentials/SingleInstanceService.cs` | 锁文件从全局的 `instance.lock` / `instance.pid` 改为 `instance-<hash>.lock` / `instance-<hash>.pid`，`<hash>` = 数据目录完整路径的 SHA-256 前 8 位 |

原因：锁原本放在 `Paths.State`（Windows 上是 `%LOCALAPPDATA%\HeyaoLauncher`），是**全局**的。把 1.0.3 与 1.0.4 解压到不同文件夹后，启动任意一个都会因为“已有实例”把参数转发给正在运行的那个然后自己退出，表现就是“双击没反应 / 新版本启动不了”。改成按数据目录取键后，不同文件夹的副本互不干扰；同一文件夹里重复启动仍然只保留一个实例，并激活已有窗口。

注意：`%APPDATA%\HeyaoLauncher\config.v1.json` 仍是各副本共享的跨版本配置，两个实例同时改设置会互相覆盖（最后写入者生效）。

### 3.17 第三方登录的 OAuth 客户端 ID 可配置（LittleSkin 应用名）

| 文件 | 改动 |
| --- | --- |
| `PCL.Core/App/Config.cs` | 新增 `Config.Launch.YggdrasilConnectClientId`（键 `LaunchYggdrasilConnectClientId`，默认空） |
| `PCL.Core/Minecraft/Profile/Authentication/YggdrasilConnectProvider.cs` | 新增 `TryGetClientId`：内置服务器（LittleSkin）若配置了自定义 ID 就优先使用，否则回落到内置 ID（`1514`） |
| `PCL.Launcher/Views/Pages/Launch/PageLoginAuth.axaml`、`PCL.Launcher/ViewModels/Launch/PageLoginAuthViewModel.cs` | OAuth 面板新增「OAuth 客户端 ID（可选）」输入框，输入即写入配置 |
| `PCL.Localization/Languages/*.axaml` | 新增 `Launch.Account.Auth.OAuthClientId` 与 `.Hint` 两个键 |

背景：LittleSkin 授权页显示的应用名，由 client id 在 LittleSkin 服务端注册的应用决定，客户端没有任何字段能覆盖；内置的 `1514` 是 PCL CE 注册的应用。要向 LittleSkin 申请一个自己的 OAuth 应用（LittleSkin 的 OIDC 不支持动态注册，`open.littleskin.cn/.well-known/openid-configuration` 里没有 `registration_endpoint`，站内也没有自助建应用入口），拿到 client id 后填进登录页的输入框即可让授权页显示自己的应用名。留空则继续使用内置 ID。

## 4. 版本号规则

- 本项目的版本线从 `1.0.0` 开始，表示“个人定制版”的迭代，不跟随 PCL CE 的 2.x；当前为 `1.0.9`。
- `1.0.4` 与 `1.0.3` 的最终构建**功能完全一致**，只把版本号 / tag / release 三者对齐（`v1.0.3` 的 tag 停在旧提交上，产物则来自更晚的提交）。
- `1.0.5` 起包含两项行为改动：软件更新页改为“手动下载”页（见 3.15），单例锁按数据目录隔离（见 3.16）。
- `1.0.6`–`1.0.7` 曾是按 Mojang AppID 审核要求做的**合规版**（开启 `CompliancePolicy.MicrosoftOnly`：仅微软正版验证、禁用离线/第三方验证、恢复上游地区限制，见 `docs/COMPLIANCE.md`）。
- `1.0.7` 修复启动体验：启动中取消立即生效（同时中止 4 个登录加载器，Waiting 态加载器也可中止）；`403 Invalid app registration` 明确提示为「当前 AppID 尚未获 Mojang 批准，正版登录暂不可用」且本次运行内不重复走设备码登录；失败/取消后不再弹回档案选择页。
- **`1.0.8` 起回退合规模式**（`CompliancePolicy.MicrosoftOnly = false`）：AppID 申请未通过且个人使用需要离线 / 第三方登录，离线验证、第三方验证（LittleSkin / authlib-injector）与地区限制解除全部恢复；`RestrictedFeaturesBridge` 回到 1.0.5 的个人构建判定。1.0.7 的启动体验修复保留。
- **`1.0.9` 起重新开启合规模式**（`CompliancePolicy.MicrosoftOnly = true`）并恢复 Release 为合规审核版（重新申请 AppID）；日常使用的「个人版」改为本地编译（临时置 false），两者共用同一 AppID。
- 需要同时改两处，否则关于页和更新比较会不一致：
  1. `src/HeyaoLauncher/PCL.Launcher/PCL.Launcher.csproj`：`<Version>`、`<AssemblyVersion>`、`<FileVersion>`、`<InformationalVersion>`
  2. `src/HeyaoLauncher/PCL.Launcher/Resources/metadata.json`：`version.base`、`version.code`（`upstream` 保持当前所基于的 PCL CE 版本）

## 5. 上游合并清单

从上游拉取新代码后，按以下顺序检查，避免品牌与隔离改动被覆盖：

1. `PCL.Launcher/PCL.Launcher.csproj`（AssemblyName、版本、图标）
2. `PCL.Launcher/Resources/metadata.json`
3. `PCL.Core/App/Paths.cs`（目录名）
4. `PCL.Core/App/Config.cs`（标题默认值、UpdateMode、TypeInfo）
5. `PCL.Core/App/Essentials/RpcService.cs`（管道前缀）
6. `PCL.Launcher.Core/AssemblyInfo.cs`（InternalsVisibleTo）
7. `PCL.Launcher.Core/Updates/UpdateManager.cs`（禁用更新）
8. `PCL.Launcher/Views/MainWindow.axaml`、`Views/Shell/TitleBar.axaml.cs`
9. `PCL.Launcher/Views/Pages/Launch/PageLaunchRight.axaml.cs`
10. `PCL.Launcher/ViewModels/Setup/PageSetupAboutViewModel.cs`
11. `PCL.Localization/Languages/zh-CN.axaml`、`en-US.axaml`、`zh-TW.axaml`、`en-GB.axaml`
12. `Assets/Images/icon.*`
13. `PCL.Launcher/UI/Bridges/RestrictedFeaturesBridge.cs`（解除地区限制）
14. `PCL.Launcher/Navigation/Catalog/SetupPageModule.cs`、`ToolsPageModule.cs`、`SubPageIds.cs`（大厅位置）
15. `PCL.Core/App/Secrets.cs`（登录与大厅配置）
16. `PCL.Core/App/Essentials/TelemetryService.cs`、`PCL.Launcher/Views/Shell/ExtraButtonsPanel.cs`（遥测与更新按钮）
17. 全局搜索 `avares://PCL.Launcher/`、`PCL CE`、`PCLCE`，确认没有残留
18. `PCL.Launcher/App.axaml.cs`、`Views/Shell/SplashWindow.axaml(.cs)`、`Views/Shell/SplashScreen.cs`（启动画面；上游没有，冲突时整体保留本项目版本）
19. `PCL.Core/IO/Ini.cs`（无 BOM 写入）、`PCL.Launcher.Core/Launch/Run.cs` 的 `_ApplyLanguageSettings`（新版本语言自动中文；上游若改回 `Encoding.UTF8` 会重现“新版本启动英文”问题）
20. `PCL.Launcher/Views/Pages/Download/InstallLoaderSelector.cs` 的 `AddVersionItems` / `CommitRows` / `CanExpand`（加载器卡片分批生成版本行、加载中也可展开）
21. `PCL.Core/IO/Files.Sync.cs` 的 `CreateDirectoryLink`、`PCL.Launcher.Core/Minecraft/Library/Net.cs` 的 `_EnsureLabyModSymlink`（LabyMod 目录联接；上游改回 `CreateSymbolicLink` 会让无管理员权限的用户安装失败）
22. `PCL.Launcher/Views/Pages/Setup/PageSetupUpdate.axaml(.cs)`、`ViewModels/Setup/PageSetupUpdateViewModel.cs`、`Composition/LauncherServiceRegistration.cs` 的 `IUpdatePolicy`（更新页是“手动下载”页；上游的通道 / CDK / 检查更新逻辑不要合并回来）
23. `PCL.Core/App/Essentials/SingleInstanceService.cs` 的锁文件命名（`instance-<hash>.lock`；改回固定的 `instance.lock` 会让不同文件夹的多版本无法共存）

合并后执行：

```powershell
.\build.ps1
```

并做一次启动冒烟测试（窗口标题应为 `Heyao Launcher`，日志无异常）。

## 6. 验证记录

- 构建：`.NET SDK 11.0.100`，`Release / win-x64 / self-contained`，0 警告 0 错误。
- 启动：在 `dist\HeyaoLauncher` 下运行 `HeyaoLauncher.exe`，约 5–15 秒后出现主窗口，标题 `Heyao Launcher`。
- 隔离：与另一个正在运行的 PCL 修改版同时运行互不影响（数据目录、单实例锁、RPC 管道均已分离）。
- 更新：启动日志中不再出现更新检查/公告请求，“重启以应用更新”按钮不再显示。
- 下载：在“下载”页选择 26.3 后点击“开始下载”，正常进入资源索引与库文件下载，不再出现地区限制提示（验证后已清理测试安装）。
- 联机：设置页出现“联机设置 / 联机大厅”，大厅公告从 `staticassets.naids.com` 正常加载，页面显示 Natayark 登录入口。
- 登录：构建时通过环境变量注入客户端配置后，产物 `PCL.Core.dll` 中才会包含对应配置；公开仓库的源码不含任何密钥。
- 更新页：设置 → 关于 → 软件更新只显示当前版本、“当前平台暂不支持应用内安装更新，请前往发布页手动下载”和“打开下载页”按钮；点击按钮打开本仓库的 `releases/latest`。
- 单例：把同一个 exe 放到两个文件夹（模拟 1.0.3 / 1.0.4），可以同时启动两个窗口；同一个文件夹里再双击则只保留一个实例并激活已有窗口（`%LOCALAPPDATA%\HeyaoLauncher` 下会出现两个 `instance-<hash>.lock`）。
