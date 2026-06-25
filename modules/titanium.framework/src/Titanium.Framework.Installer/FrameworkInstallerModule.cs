using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Titanium.Framework;

[DependsOn(
    typeof(AbpVirtualFileSystemModule)
    )]
public class FrameworkInstallerModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<FrameworkInstallerModule>();
        });
    }
}
