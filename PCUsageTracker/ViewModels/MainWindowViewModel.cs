using System;

using Avalonia.Threading;

using PCUsageTracker.Services;

namespace PCUsageTracker.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly UsageTracker _tracker;

    public MainWindowViewModel(UsageTracker tracker)
    {
        _tracker = tracker;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) => Update();
        timer.Start();
    }

    private void Update()
    {
        _tracker.Update();
    }
}
