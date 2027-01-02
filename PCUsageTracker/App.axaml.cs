using System;
using System.IO;
using System.Linq;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

using CommunityToolkit.Mvvm.Input;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using PCUsageTracker.Data;
using PCUsageTracker.Services;
using PCUsageTracker.ViewModels;
using PCUsageTracker.Views;

namespace PCUsageTracker;

public partial class App : Application
{
    public static readonly StyledProperty<string> TrayToolTipProperty =
        AvaloniaProperty.Register<App, string>(nameof(TrayToolTip), AppInfo.Name);

    public string TrayToolTip
    {
        get => GetValue(TrayToolTipProperty);
        private set => SetValue(TrayToolTipProperty, value);
    }

    public bool StartWithWindows
    {
        get => AutoStart.IsEnabled;
        set
        {
            if (value) AutoStart.Enable();
            else AutoStart.Disable();
        }
    }
    private MainWindow? _window;
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = this;
    }
    [RelayCommand]
    private void Show()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime && _window is { } win)
        {
            win.Show();
            win.WindowState = WindowState.Normal;
            win.Activate();
        }
    }

    [RelayCommand]
    private void Exit()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }
    public override void OnFrameworkInitializationCompleted()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            AppInfo.Name);
        Directory.CreateDirectory(dir);

        var dbPath = Path.Combine(dir, "usage.db");
        var backupDir = Path.Combine(dir, "Backups");
        var services = new ServiceCollection();
        services.AddDbContextFactory<AppDbContext>(o =>
            o.UseSqlite($"Data Source={dbPath}"));
        services.AddSingleton<UsageTracker>();
        services.AddSingleton<UsageStats>();
        services.AddTransient<MainWindowViewModel>();
        var provider = services.BuildServiceProvider();

        using (var db = provider.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext())
        {
            if (File.Exists(dbPath) && db.Database.GetPendingMigrations().Any())
            {
                DatabaseBackup.Create(dbPath, backupDir);
            }
            db.Database.Migrate();
            DatabaseBackup.DeleteOld(backupDir);
        }
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            var tracker = provider.GetRequiredService<UsageTracker>();
            desktop.Exit += (_, _) => tracker.Stop();
            var stats = provider.GetRequiredService<UsageStats>();
            tracker.Changed += (_, _) =>
            {
                try
                {
                    var today = DateTime.Today;
                    var total = stats.GetTotal(
                        DateOnly.FromDateTime(today),
                        DateOnly.FromDateTime(today.AddDays(1)));
                    TrayToolTip = $"Today: {(int)total.TotalHours} h {total.Minutes} min";
                }
                catch (Exception ex) when (UsageTracker.IsDbError(ex))
                {
                    Log.Error("Could not update the tray tooltip", ex);
                }
            };
            tracker.Start();

            _window = new MainWindow
            {
                DataContext = provider.GetRequiredService<MainWindowViewModel>(),
            };

            if (desktop.Args?.Contains(AutoStart.TrayArg) != true)
            {
                desktop.MainWindow = _window;
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}
