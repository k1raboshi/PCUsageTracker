using System;
using System.Runtime.InteropServices;

using Windows.Win32;
using Windows.Win32.UI.Input.KeyboardAndMouse;

namespace PCUsageTracker.Services;

public static class IdleDetector
{
    private static readonly uint StructSize = (uint)Marshal.SizeOf<LASTINPUTINFO>();

    public static TimeSpan GetIdleTime()
    {
        var info = new LASTINPUTINFO { cbSize = StructSize };

        if (!PInvoke.GetLastInputInfo(ref info))
            return TimeSpan.Zero;
        uint idleMs = unchecked(PInvoke.GetTickCount() - info.dwTime);
        return TimeSpan.FromMilliseconds(idleMs);
    }

    public static bool IsIdle(TimeSpan threshold) => GetIdleTime() >= threshold;
}
