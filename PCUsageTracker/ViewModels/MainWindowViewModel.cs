using System;
using System.Collections.Generic;
using System.Linq;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using PCUsageTracker.Models;
using PCUsageTracker.Services;

namespace PCUsageTracker.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly UsageTracker _tracker;
    private readonly UsageStats _stats;
    public bool IsDay => SelectedPeriod == Period.Day;
    public IReadOnlyList<Period> Periods { get; } = Enum.GetValues<Period>();
    [ObservableProperty]
    public partial DateTime Today { get; private set; } = DateTime.Today;
    [ObservableProperty]
    public partial IReadOnlyList<AppUsage> Usages { get; private set; } = [];
    [ObservableProperty]
    public partial DateTime? SelectedDay { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDay))]
    public partial Period SelectedPeriod { get; set; } = Period.Day;
    [ObservableProperty]
    public partial string Title { get; private set; } = "";
    [ObservableProperty]
    public partial List<TimelineBlock> Timeline { get; private set; } = [];
    [ObservableProperty]
    public partial List<DayUsage> DailyUsage { get; private set; } = [];
    [ObservableProperty]
    public partial bool IsVisible { get; set; }
    [ObservableProperty]
    public partial List<HiddenApp> HiddenApps { get; private set; } = [];
    [ObservableProperty]
    public partial List<CategoryUsage> Categories { get; private set; } = [];
    public MainWindowViewModel(UsageTracker tracker, UsageStats stats)
    {
        _tracker = tracker;
        _stats = stats;
        _tracker.Changed += OnTrackerChanged;
        SelectedDay = Today;
    }
    partial void OnSelectedDayChanged(DateTime? value) => Refresh();
    partial void OnSelectedPeriodChanged(Period value) => Refresh();
    partial void OnIsVisibleChanged(bool value) => Refresh();

    private void OnTrackerChanged(object? sender, EventArgs e)
    {
        var today = DateTime.Today;
        if (today != Today)
        {
            var wasOnToday = SelectedDay == Today;
            Today = today;
            if (wasOnToday)
            {
                SelectedDay = today;
                return;
            }
        }
        Refresh();
    }
    private void LoadData()
    {
        if (!IsVisible) return;
        if (SelectedDay is not { } date) return;
        var day = DateOnly.FromDateTime(date);
        var (from, toExclusive) = GetRange(day, SelectedPeriod);
        Title = SelectedPeriod switch
        {
            Period.Day => $"{from:ddd, d MMM yyyy}",
            Period.Week => $"{from:ddd, d MMM} - {toExclusive.AddDays(-1):ddd, d MMM yyyy}",
            Period.Month => $"{from:MMMM yyyy}",
            _ => "",
        };
        Usages = _stats.GetUsage(from, toExclusive);
        Categories = Usages
            .GroupBy(u => u.Category)
            .Select(g => new CategoryUsage(
                Category: g.Key,
                Total: TimeSpan.FromTicks(g.Sum(u => u.Total.Ticks))))
            .Where(c => c.Total >= TimeSpan.FromMinutes(1))
            .OrderByDescending(c => c.Total)
            .ToList();
        var mainApps = Usages.Where(u => u.IsMain).Select(u => u.ProcessName).ToHashSet();
        Timeline = IsDay ? _stats.GetTimeline(day, mainApps) : [];
        DailyUsage = IsDay ? [] : _stats.GetDailyUsage(from, toExclusive, mainApps);
        HiddenApps = _stats.GetHiddenApps();
    }

    private void Refresh() => TryDb("Could not load usage data", LoadData);

    private static (DateOnly From, DateOnly ToExclusive) GetRange(DateOnly day, Period period)
    {
        switch (period)
        {
            case Period.Day:
                return (day, day.AddDays(1));
            case Period.Week:
                int daysBack = ((int)day.DayOfWeek + 6) % 7;
                var monday = day.AddDays(-daysBack);
                return (monday, monday.AddDays(7));
            case Period.Month:
                DateOnly firstDayMonth = new DateOnly(day.Year, day.Month, 1);
                return (firstDayMonth, firstDayMonth.AddMonths(1));
            default:
                throw new ArgumentOutOfRangeException(nameof(period), period, null);

        }
    }

    private static void TryDb(string errorMessage, Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex) when (UsageTracker.IsDbError(ex))
        {
            Log.Error(errorMessage, ex);
        }
    }

    [RelayCommand]
    private void Hide(AppUsage app)
    {
        TryDb("Could not hide an app", () => _stats.SetHidden(app.ProcessName, true));
        Refresh();
    }

    [RelayCommand]
    private void Unhide(string processName)
    {
        TryDb("Could not unhide an app", () => _stats.SetHidden(processName, false));
        Refresh();
    }

    [RelayCommand]
    private void SetCategory(CategoryChoice choice)
    {
        TryDb("Could not change a category", () => _stats.SetCategory(choice.ProcessName, choice.Category));
        Refresh();
    }
}
