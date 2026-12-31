using UnrealBuildTool;

public class DZConvoyTarget : TargetRules
{
    public DZConvoyTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Game;
        ExtraModuleNames.Add("DZConvoy");
    }
}
