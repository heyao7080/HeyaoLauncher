> **适用版本变更（2026-12-18）**：AppID 申请未通过；自 **1.0.8** 起合规模式已关闭（`CompliancePolicy.MicrosoftOnly = false`），离线验证 / 第三方验证 / 地区限制已恢复。本文档仅描述 1.0.6–1.0.7 的合规形态，1.0.8 及以后**不再适用**。\n\n# 合规说明（Compliance Statement）

适用对象：Heyao Launcher 1.0.6 及以后的发布包（`CompliancePolicy.MicrosoftOnly = true`）。

更新时间：2026-12-18

## 1. 这是什么

Heyao Launcher 是一个**独立的第三方** Minecraft: Java 版启动器，基于开源项目 PCL CE（Apache-2.0）二次开发。
它不是 Mojang、Microsoft、Xbox 或 PCL 官方的产品，名字、图标（自绘 H 标志）和文案不暗示任何官方关联或背书。

## 2. 身份验证与所有权校验（唯一路径：Microsoft）

- 启动器**只支持微软正版登录**：走 Microsoft OAuth 2.0 授权码流程（Public client，PKCE + 回环回调 `http://localhost`，设备代码流程作兜底），由用户本人在浏览器中完成微软登录。
- 登录后依次请求 `api.minecraftservices.com/authentication/login_with_xbox`、`/entitlements/mcstore`（校验该账号确实持有 Minecraft: Java Edition）、`/minecraft/profile`；**任何一步失败都不会允许启动游戏**。
- 不保存密码；refresh token 与访问令牌仅保存在本机，用 Windows DPAPI 加密（`%APPDATA%\HeyaoLauncher\UserKey.bin`）。
- 不提供任何绕过方式：**没有离线验证 / 本地用户名档案**，没有第三方认证。

## 3. 被禁用的上游功能（`CompliancePolicy.MicrosoftOnly`）

| 上游功能 | 合规版的处理 |
| --- | --- |
| 离线验证（本地用户名档案） | 禁用：新建档案时不再提供该选项；历史离线档案在加载时被剔除，不能用于启动 |
| 第三方验证（authlib-injector / Yggdrasil Connect / LittleSkin） | 禁用：新建档案不再提供该选项；`ProfileService` 拒绝非微软类型；`Minecraft/Library/Net.cs` 不再下载 `authlib-injector.jar`；历史第三方档案被剔除 |
| 解除版本下载 / 补全 / 整合包安装的地区限制 | 撤销：`RestrictedFeaturesBridge` 恢复上游 `RegionPolicy.Evaluate(RegionPolicy.ReadWindowsSignals())` 判定，命中中国大陆时区 + 地区时按上游规则阻止 |
| 修改皮肤 / 披风 | 仅通过官方 Microsoft 档案 API 显示 / 修改登录账号本人拥有的官方皮股与披风；不提供任何第三方披风 |

## 4. 不做的事

- 不提供作弊功能，不修改游戏文件或网络协议，不注入游戏进程（`-javaagent:authlib-injector.jar` 路径在第三方档案被禁用后不会触发）。
- 不分发 Minecraft 的代码或资源，不销售、转售或分发披风。
- 不收集遥测 / 使用统计，不上传设备信息、日志或账号数据；不请求 PCL CE 的更新与公告服务器；没有自动更新。
- 不使用借用的应用 ID：只使用本项目自己向 Mojang 申请并获批的 AppID。

## 5. 分发与信息

- 源码：<https://github.com/heyao7080/HeyaoLauncher>
- 发布：<https://github.com/heyao7080/HeyaoLauncher/releases>（免费、开源）
- 隐私声明：<https://github.com/heyao7080/HeyaoLauncher/blob/main/docs/PRIVACY.md>
- 使用条款：<https://github.com/heyao7080/HeyaoLauncher/blob/main/docs/TERMS.md>
- 问题反馈：<https://github.com/heyao7080/HeyaoLauncher/issues>

## 6. 版本说明

- 1.0.3–1.0.5 为早期个人定制构建，包含离线验证 / 第三方验证 / 地区限制解除等功能，**从未获批 AppID**，请勿用于任何合规用途；
- 1.0.6 起为合规版，功能范围以上述为准。
