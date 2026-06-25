using Volo.Abp.Modularity;

namespace Titanium;

public abstract class TitaniumApplicationTestBase<TStartupModule> : TitaniumTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
