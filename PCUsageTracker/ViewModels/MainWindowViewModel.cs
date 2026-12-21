using System;
using System.Collections.Generic;

using Avalonia.Threading;

using CommunityToolkit.Mvvm.ComponentModel;

using PCUsageTracker.Models;
using PCUsageTracker.Services;

namespace PCUsageTracker.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly UsageTracker _tracker;
    private readonly UsageStats _stats;
    private readonly DispatcherTimer _timerUpdate = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly DispatcherTimer _timerGet = new() { Interval = TimeSpan.FromSeconds(30) };
    [ObservableProperty]
    public partial IReadOnlyList<AppUsage> TodayUsages { get; private set; } = [];
    public MainWindowViewModel(UsageTracker tracker, UsageStats stats)
    {
        _tracker = tracker;
        _stats = stats;
        RefreshToday();
        _timerUpdate.Tick += (_, _) => Update();
        _timerUpdate.Start();
        _timerGet.Tick += (_, _) => RefreshToday();
        _timerGet.Start();
    }

    private void Update() => _tracker.Update();

    private void RefreshToday() => TodayUsages = _stats.GetToday();
}
