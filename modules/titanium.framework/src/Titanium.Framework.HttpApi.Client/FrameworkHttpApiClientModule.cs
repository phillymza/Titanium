using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Titanium.Framework;

[DependsOn(
    typeof(FrameworkApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class FrameworkHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(FrameworkApplicationContractsModule).Assembly,
            FrameworkRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<FrameworkHttpApiClientModule>();
        });

    }
}
