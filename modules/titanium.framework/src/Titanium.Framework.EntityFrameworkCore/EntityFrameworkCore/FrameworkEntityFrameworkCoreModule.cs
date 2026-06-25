using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace Titanium.Framework.EntityFrameworkCore;

[DependsOn(
    typeof(FrameworkDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class FrameworkEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<FrameworkDbContext>(options =>
        {
            options.AddDefaultRepositories<IFrameworkDbContext>(includeAllEntities: true);
            
            /* Add custom repositories here. Example:
            * options.AddRepository<Question, EfCoreQuestionRepository>();
            */
        });
    }
}
