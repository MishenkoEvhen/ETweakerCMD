using System.Security.Principal;

namespace ETweakerCMD.Services;

public static class SystemInfoService
{
    public static bool IsRunAsAdministrator()
    {
        if (!OperatingSystem.IsWindows()) return false;
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }
}