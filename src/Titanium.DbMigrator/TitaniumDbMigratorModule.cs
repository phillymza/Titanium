using Titanium.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Titanium.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(TitaniumEntityFrameworkCoreModule),
    typeof(TitaniumApplicationContractsModule)
)]
public class TitaniumDbMigratorModule : AbpModule
{
}
