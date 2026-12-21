using System;
using System.Diagnostics;

using PCUsageTracker.Models;

using Windows.Win32;
using Windows.Win32.Foundation;

namespace PCUsageTracker.Services;

public static class ActiveWindow
{
    public static ActiveWindowInfo? GetActiveWindow()
    {
        var hwnd = PInvoke.GetForegroundWindow();
        if (hwnd.IsNull) { return null; }
        PInvoke.GetWindowThreadProcessId(hwnd, out uint pid);

        if (pid == 0) return null;

        try
        {
            using var process = Process.GetProcessById((int)pid);
            return new ActiveWindowInfo(process.ProcessName, GetTitle(hwnd));
        }
        catch (ArgumentException) { return null; } 
    }
    private static string GetTitle(HWND hwnd)
    {
        int length = PInvoke.GetWindowTextLength(hwnd);
        if (length <= 0) return string.Empty;
        Span<char> buffer = new char[length + 1];
        int copied = PInvoke.GetWindowText(hwnd, buffer);
        return new string(buffer[..copied]);
    }
}
