using Titanium.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Titanium.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class TitaniumController : AbpControllerBase
{
    protected TitaniumController()
    {
        LocalizationResource = typeof(TitaniumResource);
    }
}
