using Titanium.Localization;
using Volo.Abp.Application.Services;

namespace Titanium;

/* Inherit your application services from this class.
 */
public abstract class TitaniumAppService : ApplicationService
{
    protected TitaniumAppService()
    {
        LocalizationResource = typeof(TitaniumResource);
    }
}
