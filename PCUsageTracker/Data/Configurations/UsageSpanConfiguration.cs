using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PCUsageTracker.Data.Configurations;

public class UsageSpanConfiguration : IEntityTypeConfiguration<UsageSpan>
{
    public void Configure(EntityTypeBuilder<UsageSpan> builder)
    {
        builder.HasIndex(s => s.StartUtc);
    }
}
