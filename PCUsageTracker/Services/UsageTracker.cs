using System;
using System.Linq;

using Avalonia.Threading;

using Microsoft.EntityFrameworkCore;

using PCUsageTracker.Data;
using PCUsageTracker.Models;

namespace PCUsageTracker.Services;

public class UsageTracker
{
    public event EventHandler? Changed;
    private UsageSpan? _open;
    private string? CurrentProcess => _open?.App.ProcessName;
    private static readonly TimeSpan IdleThreshold = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan SaveInterval = TimeSpan.FromSeconds(30);
    private readonly DispatcherTimer _timerUpdate = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private DateTime _lastSaveUtc;
    private DateTime _lastTickUtc;
    private DateTime _lastSoundUtc;
    public UsageTracker(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
        _timerUpdate.Tick += (_, _) => Update();
    }
    public void Stop()
    {
        _timerUpdate.Stop();
        CloseOpenSpan(DateTime.UtcNow);
    }
    public void Update()
    {
        var now = DateTime.UtcNow;

        if (_open is not null && now - _lastTickUtc > TimeSpan.FromSeconds(10))
        {
            CloseOpenSpan(_lastTickUtc);  // end it when we last saw the PC awake
        }

        _lastTickUtc = now;
        var current = ActiveWindow.GetActiveWindow();

        if (current is not null && SoundDetector.GetPlayingApps().Contains(current.ProcessName))
        {
            _lastSoundUtc = now;
        }

        var lastInputUtc = now - IdleDetector.GetIdleTime();
        var lastActiveUtc = lastInputUtc > _lastSoundUtc ? lastInputUtc : _lastSoundUtc;

        if (now - lastActiveUtc >= IdleThreshold)
        {
            if (_open is not null)
            {
                var end = lastActiveUtc < _open.StartUtc ? _open.StartUtc : lastActiveUtc;
                CloseOpenSpan(end);
                Changed?.Invoke(this, EventArgs.Empty);
            }
            return;
        }

        if (current is null) return;

        if (current.ProcessName == CurrentProcess)
        {
            if (now - _lastSaveUtc >= SaveInterval)
            {
                SaveEnd(now);
                Changed?.Invoke(this, EventArgs.Empty);
            }

            return;
        }

        CloseOpenSpan(now);
        OpenSpan(current, now);
        _lastSaveUtc = now;
    }

    private void OpenSpan(ActiveWindowInfo window, DateTime now)
    {
        using var db = _dbFactory.CreateDbContext();
        var app = db.Apps.FirstOrDefault(x => x.ProcessName == window.ProcessName)
          ?? new TrackedApp { ProcessName = window.ProcessName };
        var path = ActiveWindow.GetExePath(window.ProcessId);
        if (path is not null && (path != app.ExePath || app.DisplayName is null))
        {
            app.ExePath = path;
            app.DisplayName = ActiveWindow.GetDisplayName(path);
        }
        _open = new UsageSpan
        {
            App = app,
            Title = window.Title,
            StartUtc = now,
            EndUtc = now,
        };

        db.UsageSpans.Add(_open);
        db.SaveChanges();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void CloseOpenSpan(DateTime now)
    {
        if (_open is null) return;
        SaveEnd(now);
        _open = null;
    }

    private void SaveEnd(DateTime now)
    {
        using var db = _dbFactory.CreateDbContext();
        db.UsageSpans
          .Where(s => s.Id == _open!.Id)
          .ExecuteUpdate(s => s.SetProperty(x => x.EndUtc, now));
        _lastSaveUtc = now;
    }
    public void Start() => _timerUpdate.Start();
}
