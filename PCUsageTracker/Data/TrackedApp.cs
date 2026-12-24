namespace PCUsageTracker.Data;

public class TrackedApp
{
    public int Id { get; set; }
    public required string ProcessName { get; set; }
    public int? ColorIndex { get; set; }
}
