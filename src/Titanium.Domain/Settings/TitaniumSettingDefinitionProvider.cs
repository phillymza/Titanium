using Volo.Abp.Settings;

namespace Titanium.Settings;

public class TitaniumSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(TitaniumSettings.MySetting1));
    }
}
