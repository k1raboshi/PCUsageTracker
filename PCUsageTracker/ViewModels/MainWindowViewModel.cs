using System;

using Avalonia.Threading;

using CommunityToolkit.Mvvm.ComponentModel;

using PCUsageTracker.Models;
using PCUsageTracker.Services;

namespace PCUsageTracker.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private static readonly TimeSpan IdleThreshold = TimeSpan.FromSeconds(10);
    private ActiveWindowInfo? _last;
    [ObservableProperty]
    public partial string CurrentApp { get; private set; } = string.Empty;

    public MainWindowViewModel()
    {
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) => Update();
        timer.Start();
    }

    private void Update()
    {
        if (IdleDetector.IsIdle(IdleThreshold))
        {
            if (_last is null) return;
            _last = null;
            CurrentApp = "idle";
            return;
        }

        var current = ActiveWindow.GetActiveWindow();
        if (current is null || current == _last) return;
        _last = current;
        Console.WriteLine($"{current.ProcessName} --- {current.Title}");
    }
}
