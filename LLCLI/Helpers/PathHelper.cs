using LLCLI.Assets;
using Microsoft.Win32;

namespace LLCLI.Helpers;

internal static class PathHelper
{
    internal static string DetectSteamGamePath()
    {
        return Registry.GetValue(
                @$"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Steam App {BuiltIn.App}",
                "InstallLocation",
                null
            ) as string
            ?? throw new InvalidOperationException("无法从注册表检测到游戏位置，请手动指定游戏位置。");
    }
}
