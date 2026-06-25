using Volo.Abp.Modularity;

namespace Titanium;

[DependsOn(
    typeof(TitaniumApplicationModule),
    typeof(TitaniumDomainTestModule)
)]
public class TitaniumApplicationTestModule : AbpModule
{

}
