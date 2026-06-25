using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Titanium.Framework.EntityFrameworkCore;

[ConnectionStringName(FrameworkDbProperties.ConnectionStringName)]
public class FrameworkDbContext : AbpDbContext<FrameworkDbContext>, IFrameworkDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public FrameworkDbContext(DbContextOptions<FrameworkDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureFramework();
    }
}
