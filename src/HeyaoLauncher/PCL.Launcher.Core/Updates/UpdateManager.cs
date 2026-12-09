using System.ComponentModel;
using System.Diagnostics;
using PCL.Core.App;
using PCL.Core.App.Localization;
using PCL.Core.IO;
using PCL.Core.Utils;
using PCL.Core.Utils.OS;

namespace PCL;

public static class UpdateManager
{
    public static bool isUpdateWaitingRestart;

    public static UpdatesWrapperModel remoteServer = new(
        new List<IUpdateSource>
        {
            new UpdatesMirrorChyanModel(),
            new UpdatesRandomModel(
            [
                new UpdatesMinioModel("https://s3.pysio.online/pcl2-ce/", "Pysio"),
                new UpdatesMinioModel(
                    "https://staticassets.naids.com/resources/pclce/",
                    "Naids")
            ]),
            new UpdatesMinioModel(
                "https://github.com/PCL-Community/PCL2_CE_Server/raw/main/",
                "GitHub")
        });

    public static Loading.LoaderCombo<JsonObject>? updateLoader;

    public static Loading.LoaderTask<int, int> serverLoader =
        new(
            Lang.Text("Update.Service.PclCe"),
            _ => LoadOnlineInfo(),
            priority: ThreadPriority.BelowNormal);

    public static bool SupportsInAppUpdate => UpdatePolicies.Current.SupportsInAppUpdate;

    public static bool IsCurrentVersionBeta
    {
        get
        {
            if (LauncherCommon.VersionBaseName.Contains("beta"))
                return true;
            return Config.Update.UpdateChannel == UpdateChannel.Beta;
        }
    }

    public static UpdateEnums.VersionStatus GetVersionStatus()
    {
        // Heyao Launcher 是个人定制构建：不连接上游更新服务器，也不自动替换程序文件。
        // 需要升级时请手动从构建者处获取新的发布包。
        return UpdateEnums.VersionStatus.Latest;
    }

    public static void UpdateStart(
        UpdateEnums.UpdateType type,
        string? receivedKey = null,
        bool forceValidated = false)
    {
        LauncherCommon.Log("[Update] 个人构建已禁用在线更新");
        LauncherCommon.RunInUi(() => UpdateUi.Current?.ShowHint(
            Lang.Text("Update.ManualDownloadRequired")));
        return;
    }

    public static void UpdateRestart(bool triggerRestartAndByEnd, bool triggerRestart = true)
    {
        try
        {
            var fileName = Path.Combine(
                LauncherPaths.ExecutableDirectory,
                "PCL",
                "Heyao Launcher.exe");
            if (!File.Exists(fileName))
            {
                LauncherCommon.Log("[System] 更新失败：未找到更新文件");
                return;
            }

            // id old new restart
            var text =
                $"update {Environment.ProcessId} \"{Basics.ExecutablePath}\" \"{fileName}\" {(triggerRestart ? "true" : "false")}";
            LauncherCommon.Log("[System] 更新程序启动，参数：" + text);
            Process.Start(
                new ProcessStartInfo(fileName)
                {
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    Arguments = text
                });
            if (triggerRestartAndByEnd)
            {
                UpdateUi.Current?.ExitApplication(true);
                LauncherCommon.Log("[System] 已由于更新强制结束程序");
            }
        }
        catch (Win32Exception ex)
        {
            LauncherCommon.Log(ex, "自动更新时触发 Win32 错误，疑似被拦截");
            UpdateUi.Current?.ShowMessageBox(
                Lang.Text("Update.Error.UpdateBlockedMessage", LauncherPaths.ExecutableDirectory),
                Lang.Text("Update.Error.UpdateBlocked"),
                Lang.Text("Common.Action.Confirm"),
                "",
                "",
                true);
        }
    }

    /// <summary>确保 PathTemp 下的 Latest.exe 是最新正式版的 PCL，它会被用于整合包打包。 如果不是，则下载一个。</summary>
    internal static void DownloadLatestPcl(Loading.LoaderBase? loaderToSyncProgress = null)
    {
        // 注意：如果要自行实现这个功能，请换用另一个文件路径，以免与官方版本冲突
        var latestPclPath = Path.Combine(LauncherPaths.Temp, "CE-Latest.exe");
        var target = remoteServer.GetLatestVersion(
            UpdateSourceChannel.Stable,
            SystemInfo.IsArm64System ? UpdateArch.Arm64 : UpdateArch.X64);
        if (target is null)
            throw new Exception(Lang.Text("Update.Error.UnableToGetUpdate"));
        if (File.Exists(latestPclPath)
            && (Files.GetFileSha256(latestPclPath) ?? "") == (target.Sha256 ?? ""))
        {
            LauncherCommon.Log("[System] 最新版 Heyao Launcher 已存在，跳过下载");
            return;
        }

        if ((Files.GetFileSha256(Basics.ExecutablePath) ?? "")
            == (target.Sha256 ?? "")) // 正在使用的版本符合要求，直接拿来用
        {
            Files.CopyFile(Basics.ExecutablePath, latestPclPath);
            return;
        }

        var loaders = remoteServer.GetDownloadLoader(
            UpdateSourceChannel.Stable,
            SystemInfo.IsArm64System ? UpdateArch.Arm64 : UpdateArch.X64,
            latestPclPath);
        var loader =
            new Loading.LoaderCombo<int>(Lang.Text("Update.Task.DownloadLatestStable"), loaders)
            {
                DisplayNameFactory = () => Lang.Text("Update.Task.DownloadLatestStable")
            };
        loader.Start();
        loader.WaitForExit();
    }

    private static void LoadOnlineInfo()
    {
        // 个人构建：不连接上游更新/公告服务器。
        LauncherCommon.Log("[Update] 已跳过在线更新与公告加载");
    }

    private static void ScheduleBasedOnConfig()
    {
        // 个人构建：完全关闭自动更新检查。
        LauncherCommon.Log("[Update] 个人构建已禁用自动更新");
    }

    /// <summary>展示社区版提示</summary>
    /// <param name="IsUpdate">是否为更新时启动</param>
    public static void ShowCeAnnounce()
    {
        // 个人构建：不展示上游社区版提示。
    }
}
