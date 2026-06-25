using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace Titanium.Framework;

[DependsOn(
    typeof(FrameworkDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class FrameworkApplicationContractsModule : AbpModule
{

}
