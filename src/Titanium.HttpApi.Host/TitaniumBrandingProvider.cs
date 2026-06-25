using Microsoft.Extensions.Localization;
using Titanium.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace Titanium;

[Dependency(ReplaceServices = true)]
public class TitaniumBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<TitaniumResource> _localizer;

    public TitaniumBrandingProvider(IStringLocalizer<TitaniumResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
