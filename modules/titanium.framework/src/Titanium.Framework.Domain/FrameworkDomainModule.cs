using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Titanium.Framework;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(FrameworkDomainSharedModule)
)]
public class FrameworkDomainModule : AbpModule
{

}
