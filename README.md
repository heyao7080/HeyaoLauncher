# Heyao Launcher（和姚启动器）

![Build](https://github.com/heyao7080/HeyaoLauncher/actions/workflows/build.yml/badge.svg)

一个基于 **PCL CE（Plain Craft Launcher 社区版）** 开源代码定制的个人 Minecraft 启动器。保留 PCL2 / PCL CE 的完整启动器功能，拥有独立的名称、图标、版本号、数据目录和更新策略，并针对个人使用做了一些体验修正（见下文）。

> 这是个人定制构建，**不是** PCL 官方发布，也不由 PCL 社区维护。使用前请阅读文末的许可与免责声明。
>
> **合规模式**（1.0.9 起，重新申请 AppID）：仓库与 Release 发布的是合规审核版——只支持微软正版登录（OAuth 登录 + Minecraft 所有权校验），禁用离线验证与第三方验证（authlib-injector / LittleSkin），并恢复上游地区限制，详见 [`docs/COMPLIANCE.md`](docs/COMPLIANCE.md)。日常使用另在本地编译「个人版」（关闭合规开关，含离线 / LittleSkin / 地区解锁），两者共用同一 AppID；1.0.8 是短暂回退的个人版状态。

---

## 立即使用

不想自己编译？直接下载 **[最新发布包](https://github.com/heyao7080/HeyaoLauncher/releases/latest)**（`HeyaoLauncher-1.0.9-win-x64.zip`，解压即用）。

自己编译后双击：

```
dist\HeyaoLauncher\HeyaoLauncher.exe
```

- 采用 **自包含（self-contained）发布**，目标电脑无需安装 .NET 运行时。
- 支持 Windows 10 1607+ / Windows 11（x64）。
- 首次启动会在 exe 同目录创建 `PCL` 数据文件夹（便携模式），用户配置存放在 `%APPDATA%\HeyaoLauncher`。
- 数据、单实例锁、RPC 管道均与 PCL / PCL CE **完全隔离**，可以与它们同时运行；首次启动约需 5–15 秒初始化。
- 因为使用独立的数据目录与加密密钥，**原有账户需要重新登录一次**。

也可以双击根目录的 `启动.bat`。

---

## 功能

功能来自 PCL CE 2.15.1（PCL2 的 C# 社区续作）。合规审核版移除了离线验证、第三方验证与地区限制解除，其余主要包括：

- Minecraft 原版 / Fabric / Forge / NeoForge / Quilt / LiteLoader 等安装
- 整合包安装、模组 / 资源包 / 光影 / 存档管理
- 多版本实例隔离、实例图标与分类
- **仅微软正版登录**（Microsoft OAuth 2.0 + PKCE + 回环回调，启动游戏前经 `/entitlements/mcstore` 校验所有权）；合规审核版不提供离线验证 / 本地用户名档案，也不提供第三方验证（authlib-injector / LittleSkin）。详见 [`docs/COMPLIANCE.md`](docs/COMPLIANCE.md)。公开仓库不含客户端配置；自建 Azure 应用需经 Mojang 批准 AppID 后才能正版登录，见 [`docs/MOJANG_APP_APPROVAL.md`](docs/MOJANG_APP_APPROVAL.md)
- 多下载源与镜像加速、Java 自动搜索与下载
- 版本下载 / 补全 / 整合包安装**保持上游地区限制**（合规版不再解除）
- 联机大厅位于 **工具 → 联机大厅**，Natayark 登录、EasyTier 联机可直接使用
- 崩溃分析、日志查看
- 自定义主页、主题、背景图与背景音乐
- **启动画面**：启动时先显示 Logo 卡片，主窗体就绪后淡出，避免几秒空白
- **新下载的版本 / 整合包默认中文界面**：首次启动自动把游戏语言设为启动器语言（并修复了 `options.txt` 带 BOM 导致游戏回退英文的问题）
- 跨平台代码基础（本项目只发布 Windows x64）

---

## 相对上游的定制

| 项目 | 上游 PCL CE | Heyao Launcher |
| --- | --- | --- |
| 产品名 | PCL CE / Plain Craft Launcher Community Edition | **Heyao Launcher** |
| 程序集 / exe | `PCL.Launcher.exe` | `HeyaoLauncher.exe` |
| 版本号 | 2.15.1（随上游） | **1.0.9**（独立版本线） |
| 图标 | PCL CE 图标 | 自绘 H 字母图标（`tools/make_icon.py` 可重新生成） |
| 窗口标题 / 标题栏 | PCL CE 标识 + CE 角标 | “Heyao Launcher”文字标识，隐藏 CE 角标 |
| 关于页 | PCL CE 团队信息 | 保留原作者与社区署名，标注“基于 PCL CE %上游版本%” |
| 自动更新 | 连接 PCL CE 更新服务器并自动替换 exe | **完全关闭**，不请求更新/公告服务器；软件更新页只保留“当前平台暂不支持应用内安装更新，请前往发布页手动下载”与一个跳转发布页的按钮 |
| 数据目录 | `%APPDATA%\PCLCE` 等 | `%APPDATA%\HeyaoLauncher` 等，便携数据仍在 `PCL` 子目录 |
| 单实例 / RPC | `PCLCE` 锁与 `PCLCE_RPC` 管道 | `HeyaoLauncher_RPC` 管道；单例锁**按数据目录隔离**，不同文件夹的多个版本可以同时运行 |
| 遥测 | 可选（默认关闭） | **强制关闭**；不初始化 Sentry、不上报设备信息 |
| “PCL CE 社区提示”卡片 | 启动页展示 | 已隐藏 |
| 地区限制 | 中国大陆时区 + 系统地区命中时禁止版本下载/补全/整合包安装 | **保持上游限制**（合规版不解除） |
| 联机大厅位置 | 顶部“工具”页 | **工具 → 联机大厅** |
| 顶部标签顺序 | 启动 / 下载 / 设置 / 工具 | **启动 / 下载 / 工具 / 设置** |
| 工具 / 设置内容 | 工具：大厅 + 工具箱 + 关于；设置：游戏 / 启动器设置 | **工具：游戏 / 启动器设置 + 联机大厅；设置：工具箱 + 关于** |
| 软件信息 / 更新 / 反馈 / 日志 | 设置 → 关于 | **设置 → 关于** |
| Natayark / 微软登录 / 大厅服务器 | 需构建时由 CI 注入密钥，否则登录与大厅不可用 | 公开仓库同样**不含密钥**，用 `PCL_*` 环境变量注入；合规版只保留微软正版登录这一种身份验证 |
| “重启以应用更新”按钮 | 更新后显示 | 已隐藏（本项目无在线更新） |
| 启动画面 | 无，直接进入主界面 | **显示 Logo / 名称 / 版本号卡片**，主窗体就绪后交叉淡出 |
| 新版本游戏语言 | 写入 `options.txt` 带 UTF-8 BOM，Minecraft 忽略 `lang`，界面变英文且后续一直英文 | **无 BOM 写入 + 首次启动强制启动器语言**，旧文件自动修复 |

完整的改动文件清单与二次开发说明见 [`docs/CUSTOMIZATION.md`](docs/CUSTOMIZATION.md)。

---

## 目录结构

```
heyao Launcher/
├─ dist/
│  └─ HeyaoLauncher/          ← 成品，双击 HeyaoLauncher.exe 使用（自包含，128 MB）
├─ src/
│  └─ HeyaoLauncher/          ← 已品牌化的可编译源码（C# / Avalonia）
├─ upstream/
│  ├─ PCL-CE/                 ← PCL CE 上游源码（Apache-2.0，参考/合并用）
│  └─ PCL2/                   ← PCL2（Plain Craft Launcher）上游源码（VB.NET，参考用）
├─ tools/
│  ├─ dotnet/                 ← 便携 .NET 11 SDK（构建用，可删除）
│  ├─ make_icon.py            ← 图标生成脚本（Pillow）
│  └─ dotnet-install.ps1      ← SDK 安装脚本
├─ build.ps1                  ← 一键发布脚本
├─ 启动.bat                   ← 启动成品
└─ README.md
```

> `upstream/PCL2` 是 PCL2（VB.NET）的公开源码，仅作参考。PCL CE 是 PCL2 的 C# 社区续作，功能更完整、可持续构建，所以本项目以 PCL CE 为代码基座。

---

## 自行构建

环境要求：

- Windows 10/11 x64
- .NET **11** SDK（项目已内置 `tools\dotnet`，版本 11.0.100）
- 首次 `restore` 需要联网访问 NuGet

一键构建：

```powershell
cd "E:\heyao Launcher"
.\build.ps1
```

手动构建：

```powershell
$env:DOTNET_ROOT = "E:\heyao Launcher\tools\dotnet"
$env:PATH = "$env:DOTNET_ROOT;$env:PATH"
tools\dotnet\dotnet.exe publish `
  src\HeyaoLauncher\PCL.Launcher\PCL.Launcher.csproj `
  -c Release -r win-x64 --self-contained true -p:Platform=x64 `
  -p:PublishSingleFile=false -o dist\HeyaoLauncher
```

产物：`dist\HeyaoLauncher\HeyaoLauncher.exe`（自包含，约 128 MB）。

> 如果系统已经安装 .NET 11 SDK，可以删除 `tools\dotnet` 以节省约 850 MB，并把 `build.ps1` 中的 dotnet 指向系统 `dotnet`。

---

## 更新与维护

- **本启动器没有在线更新**。要升级：重新构建（或拿到新的发布包），关闭启动器后整体替换 `dist\HeyaoLauncher`。
- 关闭在线更新是有意为之：上游更新源会把程序替换成 PCL CE，破坏本项目的品牌与数据隔离。
- 合并上游新版本时，请先看 [`docs/CUSTOMIZATION.md`](docs/CUSTOMIZATION.md) 中的“上游合并清单”，避免品牌改动被覆盖。
- 修改版本号需要同时改两处：`PCL.Launcher.csproj` 的 `<Version>` 系列，以及 `PCL.Launcher/Resources/metadata.json` 的 `version.base` / `version.code`。

---

## 常见问题

**Q：双击后没反应，或进程一闪而过？**
A：如果已经有一个 Heyao Launcher 在运行，新进程会把参数转交给已有实例并退出（单实例机制），这是正常的。若确认没有实例，请查看 `dist\HeyaoLauncher\PCL\Log\` 下最新的日志。

**Q：能和 PCL / PCL CE 共用配置或账户吗？**
A：默认不共用。数据目录和加密密钥都已隔离，避免互相破坏。账户需要在新启动器里重新登录。

**Q：为什么关于页还写着 PCL / PCL Community？**
A：这是对上游作者与社区的署名，也是许可证要求。Heyao Launcher 只是个人二次开发版本。

**Q：新下载的版本启动后是英文界面？**
A：已修复。此前启动器写 `options.txt` 时带了 UTF-8 BOM，Minecraft 不识别 BOM，会把 `lang` 当成未知键忽略，游戏于是回退英文并回写 `lang:en_us`。现在写入不带 BOM，且新版本 / 新整合包首次启动会强制设置为启动器语言（中文即 `zh_cn`）；带 BOM 的旧文件也会在下次启动时自动重写修复。已经玩过、有真实存档的实例仍尊重游戏内语言设置。

**Q：点 Fabric / Forge / NeoForge / LabyMod / OptiFine 这些加载器卡片时会卡一下？**
A：已修复。以前展开卡片会一次性同步生成该加载器的全部版本行（Fabric 有几百个），还要等版本列表下载完才能点。现在点击立即展开：前 24 行同步生成，其余分批渲染；版本列表没下载完时也会先展开并显示“加载中”，列表到达后自动刷新。

**Q：可以分发给自己朋友吗？**
A：可以，但请阅读下面的许可说明；公开分发时建议保留 PCL 署名并遵守 PCL 的命名要求。

---

## 许可与致谢

- **PCL CE**：Apache License 2.0。源码与许可证随发布附带（`dist\HeyaoLauncher\LICENSE`、`LICENCE.PCL.Launcher.Core`）。
- **PCL2（Plain Craft Launcher）**：其仓库采用《PCL 分发有限许可》。本项目为个人使用目的的二次开发，保留了原作者“龙腾猫跃”与 PCL Community 的署名；**如需公开分发，请先阅读并遵守该许可（包括重命名时的命名规则）**。
- 图标为本项目自绘，不包含上游图标资源。
- 非 MINECRAFT 官方产品。未经 MOJANG 或 MICROSOFT 批准，也不与 MOJANG 或 MICROSOFT 关联。

感谢龙腾猫跃创作的 PCL，以及 PCL Community 对 PCL CE 的持续维护。
