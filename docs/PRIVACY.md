# 隐私声明 / Privacy Policy

适用对象：Heyao Launcher（和姚启动器）及其发布包。

最后更新：2026-12-13

## 中文

Heyao Launcher 是一个开源的、个人使用的 Minecraft: Java 版启动器，基于 PCL CE（Apache-2.0）二次开发。它不收集、不上传任何用户数据。

- **不提供遥测**：启动器不初始化 Sentry，不上报设备信息、使用统计或崩溃数据；不连接 PCL CE 的更新与公告服务器。
- **账号数据只在本机**：微软账号的 refresh token、Minecraft 访问令牌、档案信息保存在用户自己的电脑上（便携数据目录 `PCL\` 与 `%APPDATA%\HeyaoLauncher`），并使用 Windows DPAPI 加密（`UserKey.bin`）。启动器从不接触、也不保存用户的密码。
- **不会上传游戏数据**：游戏目录、日志、存档、皮肤等均留在本机，不会发送给本项目。
- **第三方请求**：启动器只会为完成用户明确要求的操作（登录、下载游戏文件、解析版本信息）而访问微软 / Xbox / Minecraft / 资源镜像等官方接口；这些请求遵循各服务自身的隐私政策。
- **下载与更新**：发布包仅在 GitHub Releases 分发；启动器不自动更新，不发起后台下载。

如对隐私有疑问，请通过 <https://github.com/heyao7080/HeyaoLauncher/issues> 联系。

## English

Heyao Launcher is an open-source, personal-use launcher for Minecraft: Java Edition, based on PCL CE (Apache-2.0). It does not collect or upload any user data.

- **No telemetry.** The launcher does not initialize Sentry, does not report device information, usage statistics or crash data, and does not contact the PCL CE update or announcement servers.
- **Account data stays local.** The Microsoft refresh token, Minecraft access token and profile data are stored only on the user's own machine (portable `PCL\` folder and `%APPDATA%\HeyaoLauncher`) and are encrypted with Windows DPAPI (`UserKey.bin`). Passwords are never accessed or stored.
- **No game data is uploaded.** Game directories, logs, worlds and skins remain local.
- **Third-party requests** are made only to complete actions the user explicitly requested (sign-in, downloading game files, resolving version metadata), using the official Microsoft / Xbox / Minecraft endpoints and public mirrors.
- **Distribution and updates.** Builds are distributed only via GitHub Releases; the launcher does not auto-update and does not schedule background downloads.

Questions: <https://github.com/heyao7080/HeyaoLauncher/issues>
