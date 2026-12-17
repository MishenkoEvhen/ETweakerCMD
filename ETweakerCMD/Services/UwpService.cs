using ETweakerCMD.Services;

namespace ETweakerCMD.Services;

public sealed class UwpService
{
    private HashSet<string> _installedPackages = new(StringComparer.OrdinalIgnoreCase);

    public void RefreshInstalledPackages()
    {
        _installedPackages.Clear();
        string output = ProcessRunner.RunAndReadOutput(
            "powershell",
            "-NoProfile -Command \"Get-AppxPackage | Select-Object -ExpandProperty Name\""
        );

        foreach (var line in output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            _installedPackages.Add(line.Trim());
        }
    }

    public bool IsInstalled(string packageName) => _installedPackages.Contains(packageName);

    public void RemovePackage(string packageName)
    {
        ProcessRunner.RunHidden(
            "powershell",
            $"-NoProfile -Command \"Get-AppxPackage -Name '{packageName}' | Remove-AppxPackage\""
        );
    }
}