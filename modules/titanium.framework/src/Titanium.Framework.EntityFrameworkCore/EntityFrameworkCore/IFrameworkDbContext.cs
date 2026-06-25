using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Titanium.Framework.EntityFrameworkCore;

[ConnectionStringName(FrameworkDbProperties.ConnectionStringName)]
public interface IFrameworkDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
