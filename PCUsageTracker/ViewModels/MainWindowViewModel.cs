using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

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
    [NotifyCanExecuteChangedFor(nameof(GoToNextCommand))]
    public partial DateTime Today { get; private set; } = DateTime.Today;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredUsages))]
    public partial IReadOnlyList<AppUsage> Usages { get; private set; } = [];
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(GoToNextCommand))]
    public partial DateTime? SelectedDay { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDay))]
    [NotifyCanExecuteChangedFor(nameof(GoToNextCommand))]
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
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FilteredUsages))]
    public partial string SearchApp { get; set; } = "";
    public List<AppUsage> FilteredUsages => Usages
        .Where(u => u.DisplayName.Contains(SearchApp, StringComparison.OrdinalIgnoreCase))
        .ToList();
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
        var (from, toExclusive) = PeriodRange.Get(day, SelectedPeriod);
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

    public (DateOnly From, DateOnly ToExclusive) GetShownRange() =>
        PeriodRange.Get(DateOnly.FromDateTime(SelectedDay ?? Today), SelectedPeriod);

    public void Export(Stream stream, DateOnly from, DateOnly toExclusive)
    {
        var rows = _stats.GetExportRows(from, toExclusive);
        using var writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        CsvExport.Write(writer, rows, CultureInfo.CurrentCulture.TextInfo.ListSeparator);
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

    [RelayCommand]
    private void GoToPrevious()
    {
        MoveBy(-1);
    }
    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private void GoToNext()
    {
        MoveBy(1);
    }
    [RelayCommand]
    private void GoToToday()
    {
        SelectedDay = Today;
    }

    private void MoveBy(int steps)
    {
        if (SelectedDay is not { } date) return;
        var newDate = PeriodRange.Move(DateOnly.FromDateTime(date), SelectedPeriod, steps);

        if (newDate > DateOnly.FromDateTime(Today))
        {
            SelectedDay = Today;
            return;
        }

        SelectedDay = newDate.ToDateTime(TimeOnly.MinValue);
    }

    private bool CanGoNext()
    {
        if (SelectedDay is not { } date) return false;
        var (_, toExclusive) = PeriodRange.Get(DateOnly.FromDateTime(date), SelectedPeriod);
        return toExclusive <= DateOnly.FromDateTime(Today);
    }
}
