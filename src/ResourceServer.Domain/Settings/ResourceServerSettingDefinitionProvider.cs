using Volo.Abp.Settings;

namespace ResourceServer.Settings;

public class ResourceServerSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(ResourceServerSettings.MySetting1));
    }
}
