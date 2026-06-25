using Volo.Abp.Modularity;

namespace Titanium;

[DependsOn(
    typeof(TitaniumDomainModule),
    typeof(TitaniumTestBaseModule)
)]
public class TitaniumDomainTestModule : AbpModule
{

}
