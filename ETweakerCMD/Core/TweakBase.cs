using ETweakerCMD.Core;

namespace ETweakerCMD.Core;

public abstract class TweakBase(string title, string description) : ITweak
{
    public string Title { get; } = title;
    public string Description { get; } = description;
    public bool IsEnabled { get; set; }

    public virtual string GetStatusText() => IsEnabled ? "[ВКЛ]  " : "[ВЫКЛ] ";
    public virtual ConsoleColor GetStatusColor() => IsEnabled ? ConsoleColor.Green : ConsoleColor.DarkGray;
    public virtual string GetActionVerb() => "Обработка";

    public abstract void Apply();
    public abstract void RefreshState();
}