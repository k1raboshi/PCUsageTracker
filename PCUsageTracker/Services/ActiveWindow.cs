using System;
using System.Diagnostics;
using System.IO;

using PCUsageTracker.Models;

using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.System.Threading;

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
            return new ActiveWindowInfo(process.ProcessName, GetTitle(hwnd), pid);
        }
        catch (ArgumentException) { return null; }
    }

    public static string? GetExePath(uint processId)
    {
        using var handle = PInvoke.OpenProcess_SafeHandle(
            PROCESS_ACCESS_RIGHTS.PROCESS_QUERY_LIMITED_INFORMATION, false, processId);
        if (handle.IsInvalid) return null;

        Span<char> buffer = new char[1024];
        var length = (uint)buffer.Length;

        return PInvoke.QueryFullProcessImageName(
            handle, PROCESS_NAME_FORMAT.PROCESS_NAME_WIN32, buffer, ref length)
            ? new string(buffer[..(int)length])
            : null;
    }
    public static string? GetDisplayName(string exePath)
    {
        if (GetSteamFolderName(exePath) is { } steamName) return steamName;
        try
        {
            var name = FileVersionInfo.GetVersionInfo(exePath).FileDescription?.Trim();
            return string.IsNullOrEmpty(name) ? null : name;
        }
        catch (FileNotFoundException) { return null; }
    }
    private static string GetTitle(HWND hwnd)
    {
        int length = PInvoke.GetWindowTextLength(hwnd);
        if (length <= 0) return string.Empty;
        Span<char> buffer = new char[length + 1];
        int copied = PInvoke.GetWindowText(hwnd, buffer);
        return new string(buffer[..copied]);
    }

    private static string? GetSteamFolderName(string exePath)
    {
        const string marker = @"\steamapps\common\";
        var index = exePath.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (index < 0) return null;

        var rest = exePath[(index + marker.Length)..];
        var end = rest.IndexOf('\\');
        return end > 0 ? rest[..end] : null;
    }
}
