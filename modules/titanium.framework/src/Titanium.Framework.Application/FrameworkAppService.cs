using Titanium.Framework.Localization;
using Volo.Abp.Application.Services;

namespace Titanium.Framework;

public abstract class FrameworkAppService : ApplicationService
{
    protected FrameworkAppService()
    {
        LocalizationResource = typeof(FrameworkResource);
        ObjectMapperContext = typeof(FrameworkApplicationModule);
    }
}
