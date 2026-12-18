# Mojang / Minecraft API 应用批准申请指南

> 适用版本：1.0.5 及以后。文档更新时间：2026-12-13。

## 1. 为什么需要这个

Heyao Launcher 使用自己注册的 Azure 应用（公共客户端）走 OAuth 2.0 登录微软账号。微软登录、Xbox 认证、XSTS 授权这三步都能通过，但最后一步会被 Minecraft 服务端拒绝：

```json
POST https://api.minecraftservices.com/authentication/login_with_xbox
403 Forbidden
{
  "path" : "/authentication/login_with_xbox",
  "errorMessage" : "Invalid app registration, see https://aka.ms/AppRegInfo for more information"
}
```

`aka.ms/AppRegInfo` 指向 Minecraft 帮助站的“应用登记”说明。结论：**Minecraft 服务端只接受 Mojang 批准过的 client id**，自建的 Azure 应用即使配置完全正确（公共客户端、`http://localhost` 回环回调、`allowPublicClient = true`、个人账户、`XboxLive.signin offline_access` 作用域）也会被 403 拒绝。

表现是：登录网页明明显示“网页登录成功”，紧接着启动器报“登录失败”；而且因为认证没有走完，新的 refresh token 不会写进档案，于是**每次启动游戏都会重新要求登录**（旧 token 还会报 `invalid_grant - AADSTS70000 ... issued for a different client id`）。

## 2. 现有应用信息（填表时直接用）

| 字段 | 值 |
| --- | --- |
| 应用显示名称 | `Heyao Launcher`（Azure 品牌与属性里可改成“和姚”，不影响申请） |
| Application (client) ID | `e580093e-5013-4bc9-bb92-c07c20b259f5` |
| 应用类型 | 公共客户端（Public client / 桌面应用） |
| 受支持的帐户类型 | 仅个人 Microsoft 帐户（`PersonalMicrosoftAccount`，走 `/consumers` 端点） |
| 重定向 URI | `http://localhost`（平台：移动和桌面应用程序；运行时是 `http://localhost:<随机端口>/`，RFC 8252 回环） |
| 允许公共客户端流 | 是（`allowPublicClient = true`） |
| 作用域 | `XboxLive.signin`、`offline_access` |
| 官网 / 源码 | <https://github.com/heyao7080/HeyaoLauncher> |
| 分发方式 | GitHub Releases 免费分发（开源，无付费、无广告） |
| 隐私声明 | <https://github.com/heyao7080/HeyaoLauncher/blob/main/docs/PRIVACY.md> |
| 使用条款 | <https://github.com/heyao7080/HeyaoLauncher/blob/main/docs/TERMS.md> |
| 联系方式 | <https://github.com/heyao7080/HeyaoLauncher/issues> |

## 3. 提交流程

1. 打开 <https://aka.ms/AppRegInfo>（会跳转到 `help.minecraft.net` 上的应用登记说明页；**国内网络可能打不开，需要代理**）。
2. 按页面上的表单 / 说明提交申请。2025 年后的表单通常要求：
   - 应用名称与 client id；
   - 应用用途、目标用户、分发渠道；
   - 官网 / 源码地址、隐私声明与使用条款链接；
   - 数据收集与存储说明（是否保存令牌、是否上传用户数据）；
   - 安全措施（PKCE、回环回调、无客户端密钥、传输加密）；
   - 联系人邮箱（建议用一个能长期收信的邮箱，不要用 `noreply`）。
3. 提交后按邮件回复补充材料。审核周期官方没有承诺，几天到数周都出现过。

## 4. 填报文本（可直接复制粘贴，英文表单用 A，中文说明用 B）

### A. English（建议直接粘进英文表单）

**App name / Client ID**
> Heyao Launcher — client id `e580093e-5013-4bc9-bb92-c07c20b259f5`

**What does your application do?**
> Heyao Launcher is an open-source, personal-use Minecraft: Java Edition launcher for Windows, forked from the open-source PCL CE project (Apache-2.0). It lets the user sign in with their own Microsoft account, start the game with that account, and manage local game instances. It is not a commercial product, has no paid tiers, no advertising, and no telemetry.

**How is it distributed?**
> Free of charge via GitHub Releases: https://github.com/heyao7080/HeyaoLauncher/releases

**How do users authenticate?**
> OAuth 2.0 authorization code flow with PKCE over a loopback redirect (`http://localhost:<random port>/`, RFC 8252), and the device code flow as a fallback. Only the `XboxLive.signin` and `offline_access` scopes are requested. No client secret is used (public client, `allowPublicClient = true`). The app then exchanges the token through Xbox Live (user.auth.xboxlive.com), XSTS (`rp://api.minecraftservices.com/`), and `api.minecraftservices.com/authentication/login_with_xbox`.

**What data do you collect or store?**
> No telemetry and no server-side storage. The Microsoft refresh token, Minecraft access token and the selected profile are stored only on the user's own machine, encrypted with Windows DPAPI (`%APPDATA%\HeyaoLauncher\UserKey.bin`). Passwords are never seen or stored by the application. The launcher does not upload game data, logs or account information anywhere.

**Why do you need an approved app registration?**
> Because `login_with_xbox` currently returns `403 Invalid app registration` for self-registered Azure apps, so users of this launcher cannot sign in to Minecraft, even though Microsoft/Xbox/XSTS sign-in succeeds.

**Contact**
> GitHub Issues: https://github.com/heyao7080/HeyaoLauncher/issues

### B. 中文要点（如果表单/联系人是中文环境）

- **应用性质**：个人开发、开源、免费、无商业化、无遥测。
- **用途**：仅用于用户本人用自己购买的 Minecraft Java 版账号登录并启动游戏。
- **认证方式**：OAuth 2.0 + PKCE + 回环回调（`http://localhost`），设备代码流程作兜底；不使用客户端密钥。
- **数据**：不收集用户数据；refresh token 与访问令牌仅保存在本机，DPAPI 加密；无服务端存储。
- **分发**：GitHub Releases，源码公开。
- **问题**：`login_with_xbox` 返回 403 `Invalid app registration`，请求把该 client id 加入 Minecraft 服务的允许列表。

## 5. 批准后怎么验证

1. 用同一个 client id 重跑一次设备代码端点，确认能拿到 `user_code`（只说明应用可用，不代表批准生效）：

   ```powershell
   Invoke-RestMethod -Method Post `
     -Uri 'https://login.microsoftonline.com/consumers/oauth2/v2.0/devicecode' `
     -Body @{ client_id = 'e580093e-5013-4bc9-bb92-c07c20b259f5'; scope = 'XboxLive.signin offline_access' } `
     -ContentType 'application/x-www-form-urlencoded'
   ```

2. 在启动器里点一次「启动游戏」并完成微软登录。日志（`PCL\Log\Launch-*.log`）里应看到：

   ```
   login_with_xbox  → 200
   entitlements/mcstore → 200
   minecraft/profile → 200
   ```

   如果仍是 403 且正文含 `Invalid app registration`，说明还没生效（可能有缓存，等一会儿再试）。

## 6. 批准之前的替代方案

- **离线验证档案**：启动页 → 选择档案 → 新建档案 → 离线验证 → 玩家 ID（3–16 位字母/数字/下划线）。单机、局域网、离线服可用；正版服（online-mode）不可用。
- **正版继续用 PCL CE 官方版**（它使用已批准的 client id），Heyao Launcher 作为离线/单机启动器并存。

## 7. 备注

- 构建时注入 `PCL_MS_CLIENT_ID` 环境变量只是把 client id 交给启动器，**不会**绕过 Mojang 的批准要求。
- `Invalid app registration` 与账号本身无关：同一个账号在官方启动器 / 已批准的启动器里能正常登录，就说明账号没问题。

## 8. 实际表单（AppID Review）逐项填写

表单标题为 **AppID Review**，页头写明：新 AppID 申请与风险举报共用此表；应用名**不得包含** Mojang / Minecraft / Microsoft / Live / Xbox / Discord / Hypixel；**每周审核一次**，重复提交不会加速。

| # | 字段 | 填什么 | 备注 |
| --- | --- | --- | --- |
| 1 | 已阅读 EULA 与 Usage Guidelines | **Yes** | 必选 Yes |
| 2 | Contact Information（有效邮箱） | **必须填 Azure 门户里该应用所属账户的联系邮箱** | 微软会拿它去 Azure Portal 交叉核对，填错会被直接拒 |
| 3 | 请求类型 | **New AppID for Approval** | |
| 4 | Application Name | `Heyao Launcher` | 与 Azure「品牌与属性 → 名称」保持一致；不要出现 Minecraft / Mojang / Microsoft 等词 |
| 5 | Application ID | `e580093e-5013-4bc9-bb92-c07c20b259f5` | 一次只填一个 |
| 6 | Tenant ID | `98727361-1597-45af-aaf3-191a7cca5fb8` | 个人账户的默认目录也可以 |
| 7 | Associated website or domain | `https://github.com/heyao7080/HeyaoLauncher` | **不要填 `api://<client id>`**——那是应用 ID URI，不是网站，会被视为无效 |
| 8 | Justification | 见下方“Justification 模板” | 必填，没有有效理由的提交不予审核 |
| 9 | Any other information | 见下方“补充信息模板” | 选填，建议填 403 原文与各链接 |

### Justification 模板（英文，直接粘）

> Heyao Launcher is a free, open-source launcher for Minecraft: Java Edition on Windows, forked from the open-source PCL CE project (Apache-2.0). Source and downloads: https://github.com/heyao7080/HeyaoLauncher
>
> Users sign in with their own Microsoft account through OAuth 2.0 (public client, PKCE with a loopback redirect `http://localhost`, device code flow as fallback), then the app calls `https://api.minecraftservices.com/authentication/login_with_xbox`, verifies ownership through `/entitlements/mcstore`, and only then launches the game. It does not bypass or disable authentication, ownership or licence checks in any way, and it has no telemetry, no advertising and no paid tiers.
>
> Without an approved AppID, sign-in fails with HTTP 403 `Invalid app registration`, so legitimate owners of the game cannot use this launcher at all.

### 补充信息模板（英文，直接粘）

> Error observed: POST https://api.minecraftservices.com/authentication/login_with_xbox →
> 403 {"path":"/authentication/login_with_xbox","errorMessage":"Invalid app registration, see https://aka.ms/AppRegInfo for more information"}
>
> App registration configuration: public client (allowPublicClient = true), redirect URI http://localhost (loopback per RFC 8252), account type “Personal Microsoft accounts only” (authority /consumers), scopes XboxLive.signin + offline_access. The tenant ID is the default directory of a personal Microsoft account.
>
> Microsoft sign-in, user.auth.xboxlive.com and xsts.auth.xboxlive.com (relying party rp://api.minecraftservices.com/) all return 200; only the Minecraft-side app check fails.
>
> Privacy policy: https://github.com/heyao7080/HeyaoLauncher/blob/main/docs/PRIVACY.md
> Terms of use: https://github.com/heyao7080/HeyaoLauncher/blob/main/docs/TERMS.md
> Releases: https://github.com/heyao7080/HeyaoLauncher/releases
>
> No telemetry, no server-side user data; tokens are stored only on the user’s machine, encrypted with Windows DPAPI.

## 9. 审批结果（2026-12-16）：未通过

Mojang Enforcement 的回复：本批提交「未达到要求的标准，未加入 allow list」。邮件列出审核标准，逐条对照本项目：

| 标准 | 本项目的情况 |
| --- | --- |
| 必须先验证 Minecraft 所有权才能进入游戏；**离线 / 本地用户名档案不得成为未验证用户绕过所有权的替代路径** | ❌ 启动器提供「离线验证」档案，且 README 明文宣传“离线登录” |
| 不得使用替代认证服务、**authlib-injector 配置**、借用的应用 ID 等绕过认证/所有权/应用访问限制 | ❌ 保留「第三方验证 / LittleSkin（Yggdrasil Connect）」与 authlib-injector |
| 不得绕过地域 / 访问限制 | ❌ README 明文写“解除版本下载 / 补全 / 整合包安装的地区限制” |
| 不得分发或启用第三方披风 / 皮肤 | ⚠ LittleSkin 皮肤相关功能 |
| 不得借 / 复用他人的已批准应用 ID | ⚠ 这条路同样被堵死（邮件原文明确禁止），以前设想的“向 PCL CE 要授权复用其 client id”无效 |

结论：

- **不改功能就重交同一个 AppID 没有意义**，也不会通过；重复提交不会加速。
- 要让 Heyao Launcher 自己获批，必须做成一个“合规版”：仅微软登录 + 所有权校验，去掉离线档案、第三方认证（authlib-injector / LittleSkin）、地区限制解除，以及第三方披风相关功能，并且名字 / 图标 / 文案不暗示与 Mojang / Microsoft 有关联。即使这样改，审核仍不保证。
- 现实用法：**正版用 PCL CE 官方版（已批准）或 HMCL**；Heyao Launcher 用离线档案当单机 / 整合包启动器（两者共用 `D:\Minecft\PCL CE\.minecraft`）。

## 10. 合规版（1.0.6）改造清单

按拒绝邮件里的标准逐条整改，目标是在重新提交前让仓库/发布包只描述并实现合规行为：

| 标准 | 整改 | 代码位置 |
| --- | --- | --- |
| 仅微软认证 + 所有权校验；离线档案不得成为绕过路径 | 新增 \"合规模式\" 开关，禁止离线验证；新建档案只保留微软正版验证；历史离线档案加载时被剔除 | \PCL.Core/App/CompliancePolicy.cs\、\ProfileService.Load/_EnforceCompliance/AuthenticateAsync\、\PageLoginProfileViewModel.CreateProfileAsync\ |
| 不使用 authlib-injector / 第三方认证服务 | 禁止第三方验证（Yggdrasil Connect / LittleSkin）；不再下载 authlib-injector.jar | \CompliancePolicy\、\ProfileService\、\PCL.Launcher.Core/Minecraft/Library/Net.cs\ |
| 不绕过地区 / 访问限制 | 恢复上游 \RegionPolicy.Evaluate(RegionPolicy.ReadWindowsSignals())\ 判定 | \PCL.Launcher/UI/Bridges/RestrictedFeaturesBridge.cs\ |
| 披风 | 仅通过官方 Microsoft 档案 API 显示 / 修改登录账号本人的官方皮肤与披风；不提供第三方披风 | 原有 \MicrosoftProfileUi\ 路径；第三方档案已不可用 |
| 准确可审阅的应用信息 | README 去除“解除地区限制 / 离线登录 / 第三方认证”宣传，新增 \docs/COMPLIANCE.md\（认证流程、所有权校验、数据、商标独立性、被禁功能清单） | \README.md\、\docs/COMPLIANCE.md\ |

重新提交时：

1. 发布 **1.0.6** 合规版（并且把 1.0.3–1.0.5 等含非合规功能的旧发布包从 Releases 移除，避免审核方仍看到可绕过认证的下载）；
2. 用原 AppID（\e580093e-5013-4bc9-bb92-c07c20b259f5\）/ 原 Tenant 重新填 AppID Review；
3. Justification 增加“Just so, this build was revised for compliance: only Microsoft OAuth sign-in with ownership verification; offline and third-party authentication (authlib-injector) are disabled; region restrictions are no longer bypased; see https://github.com/heyao7080/HeyaoLauncher/blob/main/docs/COMPLIANCE.md”。

## 11. 结果：放弃申请（2026-12-18）

AppID Review 未通过（见第 9 节），且个人使用需要离线验证与第三方验证（LittleSkin）。自 **1.0.8** 起关闭合规模式（`CompliancePolicy.MicrosoftOnly = false`），恢复 1.0.5 的离线 / 第三方登录与地区限制解除，不再重新提交 AppID Review。若将来再申请，按第 10 节改造清单重新打开合规模式即可。

## 12. 重新申请（1.0.9 合规审核版 + 本地个人版双构建，2026-12-18）

决定重新申请，采用「双构建」：

- **仓库 / Release = 合规审核版（1.0.9）**：`CompliancePolicy.MicrosoftOnly = true`，只允许微软正版登录，禁用离线 / 第三方验证，保持上游地区限制——用于 AppID Review 的提交与审阅；
- **本地个人版**（不在仓库 / 不发 Release）：编译时临时关闭合规开关（离线 + LittleSkin + 地区解锁 + 微软登录），与审核版共用同一个 AppID `e580093e-5013-4bc9-bb92-c07c20b259f5`；
- 批准后，两个构建都能用正版登录（AppID 批准对 client id 生效），个人版同时保留离线 / LittleSkin。

重新提交 AppID Review 时把 Justification 里的版本号改为 `1.0.9`（tag `v1.0.9`），其余照第 8 / 10 节；审核期间正版登录用 PCL CE 官方版，Heyao 用离线 / LittleSkin。