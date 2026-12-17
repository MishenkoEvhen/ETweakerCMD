using ETweakerCMD.Core;

namespace ETweakerCMD.Tweaks;

public sealed class DelegateTweak : TweakBase
{
    private readonly Func<bool> _checkState;
    private readonly Action<bool> _applyAction;

    public DelegateTweak(
        string title,
        string description,
        Func<bool> checkState,
        Action<bool> applyAction) : base(title, description)
    {
        _checkState = checkState;
        _applyAction = applyAction;
        RefreshState();
    }

    public override void RefreshState() => IsEnabled = _checkState();
    public override void Apply() => _applyAction(IsEnabled);
}