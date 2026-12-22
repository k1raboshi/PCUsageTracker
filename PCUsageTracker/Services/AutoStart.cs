using System;

using Microsoft.Win32;

namespace PCUsageTracker.Services;

public static class AutoStart
{
    public const string TrayArg = "--tray";
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "PCUsageTracker";
    public static bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
            return key?.GetValue(AppName) is not null;
        }
    }
    public static void Enable()
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath);
        var exePath = Environment.ProcessPath;
        if (!string.IsNullOrEmpty(exePath))
        {
            key.SetValue(AppName, $"\"{exePath}\" {TrayArg}");
        }
    }
    public static void Disable()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
        if (key is null) return;
        key.DeleteValue(AppName, throwOnMissingValue: false);
    }
}
