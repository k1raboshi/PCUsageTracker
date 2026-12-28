namespace PCUsageTracker;

public static class AppInfo
{
#if DEBUG
    public const string Name = "PCUsageTracker.Dev";
#else
    public const string Name = "PCUsageTracker";
#endif
}
