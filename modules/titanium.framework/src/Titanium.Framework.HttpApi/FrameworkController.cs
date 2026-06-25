using Titanium.Framework.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Titanium.Framework;

public abstract class FrameworkController : AbpControllerBase
{
    protected FrameworkController()
    {
        LocalizationResource = typeof(FrameworkResource);
    }
}
