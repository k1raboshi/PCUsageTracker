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
            return TimeSpan.Zero; // treat failure as "active" so we never lose real usage

        // Both values are 32-bit millisecond tick counts that wrap every ~49.7 days.
        // Unsigned subtraction gives the right answer across the wrap, and unchecked
        // keeps it working even if overflow checking is turned on in the project.
        uint idleMs = unchecked((uint)Environment.TickCount - info.dwTime);
        return TimeSpan.FromMilliseconds(idleMs);
    }

    public static bool IsIdle(TimeSpan threshold) => GetIdleTime() >= threshold;
}
