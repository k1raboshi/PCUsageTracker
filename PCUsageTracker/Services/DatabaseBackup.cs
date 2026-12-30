using System;
using System.IO;
using System.Linq;

using Microsoft.Data.Sqlite;

namespace PCUsageTracker.Services;

public static class DatabaseBackup
{
    private const int CopiesToKeep = 3;

    public static void Create(string dbPath, string backupDir)
    {
        Directory.CreateDirectory(backupDir);
        var backupPath = Path.Combine(backupDir, $"usage-{DateTime.Now:yyyy-MM-dd-HHmmss}.db");

        using var source = new SqliteConnection($"Data Source={dbPath};Pooling=False");
        using var target = new SqliteConnection($"Data Source={backupPath};Pooling=False");
        source.Open();
        target.Open();
        source.BackupDatabase(target);
    }

    public static void DeleteOld(string backupDir)
    {
        if (!Directory.Exists(backupDir)) return;

        try
        {
            var oldFiles = Directory.GetFiles(backupDir, "usage-*.db")
                .OrderDescending()
                .Skip(CopiesToKeep);

            foreach (var file in oldFiles)
            {
                File.Delete(file);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log.Error("Could not delete old backups", ex);
        }
    }
}
