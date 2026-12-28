namespace PCUsageTracker.Data;

public class TrackedApp
{
    public int Id { get; set; }
    public required string ProcessName { get; set; }
    public int? ColorIndex { get; set; }
    public bool IsHidden { get; set; }
    public AppCategory? Category { get; set; }
    public string? ExePath { get; set; }
    public string? DisplayName { get; set; }
}
