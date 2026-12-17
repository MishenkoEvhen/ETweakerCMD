using ETweakerCMD.Core;

namespace ETweakerCMD.Core;

public sealed record TweakCategory(string Name, IReadOnlyList<ITweak> Tweaks);