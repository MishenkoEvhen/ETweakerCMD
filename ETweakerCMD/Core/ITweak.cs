namespace ETweakerCMD.Core;

public interface ITweak
{
    string Title { get; }
    string Description { get; }
    bool IsEnabled { get; set; }

    string GetStatusText();
    ConsoleColor GetStatusColor();
    string GetActionVerb();
    void Apply();
    void RefreshState();
}
