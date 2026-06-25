using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Titanium.Data;

/* This is used if database provider does't define
 * ITitaniumDbSchemaMigrator implementation.
 */
public class NullTitaniumDbSchemaMigrator : ITitaniumDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
