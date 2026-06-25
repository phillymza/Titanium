using Volo.Abp.Modularity;

namespace Titanium.Framework;

[DependsOn(
    typeof(FrameworkDomainModule),
    typeof(FrameworkTestBaseModule)
)]
public class FrameworkDomainTestModule : AbpModule
{

}
