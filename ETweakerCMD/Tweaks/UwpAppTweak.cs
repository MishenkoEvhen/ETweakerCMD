using ETweakerCMD.Core;
using ETweakerCMD.Services;

namespace ETweakerCMD.Tweaks;

public sealed class UwpAppTweak : TweakBase
{
    private readonly UwpService _uwpService;
    public string PackageName { get; }
    public bool IsInstalled { get; private set; }

    public UwpAppTweak(string displayName, string packageName, UwpService uwpService)
        : base(displayName, $"Пакет: {packageName} (отметьте [УДАЛ] для удаления)")
    {
        PackageName = packageName;
        _uwpService = uwpService;
        RefreshState();
    }

    public override string GetStatusText()
    {
        if (IsEnabled) return "[УДАЛ] ";
        return IsInstalled ? "[УСТ]  " : "[НЕТ]  ";
    }

    public override ConsoleColor GetStatusColor()
    {
        if (IsEnabled) return ConsoleColor.Red;
        return IsInstalled ? ConsoleColor.Green : ConsoleColor.DarkGray;
    }

    public override string GetActionVerb() => IsEnabled ? "Удаление" : "Пропуск";

    public override void RefreshState()
    {
        IsInstalled = _uwpService.IsInstalled(PackageName);
        if (!IsInstalled) IsEnabled = false;
    }

    public override void Apply()
    {
        if (IsEnabled && IsInstalled)
        {
            _uwpService.RemovePackage(PackageName);
        }
    }
}