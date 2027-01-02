using System.Collections.Generic;
using System.Globalization;
using System.IO;

using PCUsageTracker.Models;

namespace PCUsageTracker.Services;

public static class CsvExport
{
    public static void Write(TextWriter writer, IEnumerable<ExportRow> rows, string separator)
    {
        writer.WriteLine(string.Join(separator, "App", "Category", "Start", "End", "Duration"));
        foreach (var r in rows)
        {
            writer.WriteLine(string.Join(separator,
                Text(r.App), r.Category?.ToString() ?? "",
                r.Start.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                r.End.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                $"{(int)r.Duration.TotalHours}:{r.Duration:mm\\:ss}"));
        }
    }

    private static string Text(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
}
