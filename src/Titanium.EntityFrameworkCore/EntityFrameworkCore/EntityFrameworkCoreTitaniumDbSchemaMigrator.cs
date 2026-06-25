using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Titanium.Data;
using Volo.Abp.DependencyInjection;

namespace Titanium.EntityFrameworkCore;

public class EntityFrameworkCoreTitaniumDbSchemaMigrator
    : ITitaniumDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreTitaniumDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the TitaniumDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<TitaniumDbContext>()
            .Database
            .MigrateAsync();
    }
}
