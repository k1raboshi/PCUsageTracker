using System.Collections.Generic;

using CommunityToolkit.Mvvm.ComponentModel;

using PCUsageTracker.Models;
using PCUsageTracker.Services;

namespace PCUsageTracker.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly UsageTracker _tracker;
    private readonly UsageStats _stats;
    [ObservableProperty]
    public partial IReadOnlyList<AppUsage> TodayUsages { get; private set; } = [];
    public MainWindowViewModel(UsageTracker tracker, UsageStats stats)
    {
        _tracker = tracker;
        _tracker.Start();
        _stats = stats;
        RefreshToday();
        _tracker.Changed += (_, _) => RefreshToday();
    }

    private void Update() => _tracker.Update();

    private void RefreshToday() => TodayUsages = _stats.GetToday();
}
