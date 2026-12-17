using ETweakerCMD.Services;
using ETweakerCMD.Core;
using ETweakerCMD.Services;

namespace ETweakerCMD.Tweaks;

public sealed class ChkdskTimeoutTweak()
    : TweakBase("Установить тайм-аут для Chkdsk на 1 минуту", "Время ожидания перед проверкой диска при загрузке (60 сек)")
{
    public override void RefreshState() => IsEnabled = false;

    public override void Apply()
    {
        if (IsEnabled)
        {
            ProcessRunner.RunHidden("chkntfs", "/t:60");
        }
    }
}