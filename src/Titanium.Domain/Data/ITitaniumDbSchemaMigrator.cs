using System.Threading.Tasks;

namespace Titanium.Data;

public interface ITitaniumDbSchemaMigrator
{
    Task MigrateAsync();
}
