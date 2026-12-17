using ETweakerCMD.Services;
using Microsoft.Win32;
using ETweakerCMD.Core;

namespace ETweakerCMD.Tweaks;

public sealed class WindowsUpdateTweak : TweakBase
{
    private const string PolicyPath = @"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU";

    public WindowsUpdateTweak()
        : base("Приостановить службу Windows Update", "Останавливает службу wuauserv и блокирует автообновление")
    {
        RefreshState();
    }

    public override void RefreshState()
    {
        if (!OperatingSystem.IsWindows())
        {
            IsEnabled = false;
            return;
        }

        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(PolicyPath);
            IsEnabled = key?.GetValue("NoAutoUpdate") is int val && val == 1;
        }
        catch
        {
            IsEnabled = false;
        }
    }

    public override void Apply()
    {
        if (!OperatingSystem.IsWindows()) return;

        using (var key = Registry.LocalMachine.CreateSubKey(PolicyPath))
        {
            key.SetValue("NoAutoUpdate", IsEnabled ? 1 : 0, RegistryValueKind.DWord);
        }

        if (IsEnabled)
        {
            ProcessRunner.RunHidden("sc", "stop wuauserv");
            ProcessRunner.RunHidden("sc", "config wuauserv start= disabled");
        }
        else
        {
            ProcessRunner.RunHidden("sc", "config wuauserv start= demand");
            ProcessRunner.RunHidden("sc", "start wuauserv");
        }
    }
}