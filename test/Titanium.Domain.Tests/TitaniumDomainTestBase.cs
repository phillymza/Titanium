using Volo.Abp.Modularity;

namespace Titanium;

/* Inherit from this class for your domain layer tests. */
public abstract class TitaniumDomainTestBase<TStartupModule> : TitaniumTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
