using UnrealBuildTool;

public class DZConvoyEditorTarget : TargetRules
{
    public DZConvoyEditorTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Editor;
        ExtraModuleNames.Add("DZConvoy");
    }
}
