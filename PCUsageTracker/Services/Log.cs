using System;
using System.IO;

namespace PCUsageTracker.Services;

public static class Log
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        AppInfo.Name,
        "errors.log");

    public static void Error(string message, Exception ex)
    {
        var text = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}";
        try
        {
            File.AppendAllText(FilePath, text);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Nowhere left to report this, so skip it.
        }
    }
}
