using System;

namespace PCUsageTracker.Data;

public class UsageSpan
{
    public int Id { get; set; }
    public int AppId { get; set; }
    public required TrackedApp App { get; set; }
    public required string Title { get; set; }
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
}
