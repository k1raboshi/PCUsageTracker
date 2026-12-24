using Microsoft.EntityFrameworkCore;

namespace PCUsageTracker.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UsageSpan> UsageSpans => Set<UsageSpan>();
    public DbSet<TrackedApp> Apps => Set<TrackedApp>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
