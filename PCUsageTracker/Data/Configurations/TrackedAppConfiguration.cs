using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PCUsageTracker.Data.Configurations;

public class TrackedAppConfiguration : IEntityTypeConfiguration<TrackedApp>
{
    public void Configure(EntityTypeBuilder<TrackedApp> builder)
    {
        builder.HasIndex(a => a.ProcessName).IsUnique();

        builder.Property(a => a.Category).HasConversion<string>();
    }
}
