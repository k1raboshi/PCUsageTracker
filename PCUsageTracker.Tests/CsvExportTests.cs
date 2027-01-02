using PCUsageTracker.Data;
using PCUsageTracker.Models;
using PCUsageTracker.Services;

namespace PCUsageTracker.Tests;

public sealed class CsvExportTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    [Theory]
    [InlineData("a, \"b\"", "\"a, \"\"b\"\"\"")]
    [InlineData("a;b", "\"a;b\"")]
    [InlineData("Блокнот", "\"Блокнот\"")]
    public void App_name_is_escaped(string name, string expected)
    {
        var start = new DateTime(2026, 12, 30, 10, 0, 0);
        var writer = new StringWriter();

        CsvExport.Write(writer, [new ExportRow(name, AppCategory.Work, start, start.AddMinutes(90), TimeSpan.FromMinutes(90))], ";");

        Assert.Equal($"{expected};Work;2026-12-30 10:00:00;2026-12-30 11:30:00;1:30:00",
            writer.ToString().Split(Environment.NewLine)[1]);
    }

    [Fact]
    public void Rows_are_not_grouped_are_cut_at_midnight_and_skip_hidden_apps()
    {
        _db.AddApp("rider");
        _db.AddApp("secret", isHidden: true);
        _db.AddSpan("rider", "2026-12-30 23:30", "2026-12-31 01:00");
        _db.AddSpan("rider", "2026-12-30 10:00", "2026-12-30 10:05");
        _db.AddSpan("secret", "2026-12-30 12:00", "2026-12-30 13:00");

        var rows = new UsageStats(_db).GetExportRows(
            new DateOnly(2026, 12, 30),
            new DateOnly(2026, 12, 31));

        Assert.Equal([5, 30], rows.ConvertAll(r => r.Duration.TotalMinutes));
    }

    [Fact]
    public void Times_are_cut_to_whole_seconds_and_empty_rows_are_skipped()
    {
        _db.AddApp("rider");
        _db.AddSpan("rider", "2026-12-30 10:00:00.9", "2026-12-30 10:00:02.1"); // 1.2 s, shown as 2
        _db.AddSpan("rider", "2026-12-30 10:00:05.1", "2026-12-30 10:00:05.8"); // same second, skipped

        var rows = new UsageStats(_db).GetExportRows(
            new DateOnly(2026, 12, 30),
            new DateOnly(2026, 12, 31));

        Assert.Equal([2], rows.ConvertAll(r => r.Duration.TotalSeconds));
    }
}
