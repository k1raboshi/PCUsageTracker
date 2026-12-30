using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

using PCUsageTracker.Data;

namespace PCUsageTracker.Tests;

public sealed class TestDb : IDbContextFactory<AppDbContext>, IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly DbContextOptions<AppDbContext> _options;

    public TestDb()
    {
        _connection.Open();
        _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;

        using var db = CreateDbContext();
        db.Database.EnsureCreated();
    }

    public AppDbContext CreateDbContext() => new(_options);

    public void AddApp(string name, bool isHidden = false)
    {
        using var db = CreateDbContext();
        db.Apps.Add(new TrackedApp { ProcessName = name, IsHidden = isHidden });
        db.SaveChanges();
    }

    public void AddSpan(string appName, string start, string end)
    {
        using var db = CreateDbContext();
        db.UsageSpans.Add(new UsageSpan
        {
            App = db.Apps.Single(a => a.ProcessName == appName),
            Title = "",
            StartUtc = DateTime.Parse(start).ToUniversalTime(),
            EndUtc = DateTime.Parse(end).ToUniversalTime(),
        });
        db.SaveChanges();
    }

    public void Dispose() => _connection.Dispose();
}
