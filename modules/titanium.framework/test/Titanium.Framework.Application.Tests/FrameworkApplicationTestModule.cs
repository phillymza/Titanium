using Volo.Abp.Modularity;

namespace Titanium.Framework;

[DependsOn(
    typeof(FrameworkApplicationModule),
    typeof(FrameworkDomainTestModule)
    )]
public class FrameworkApplicationTestModule : AbpModule
{

}
