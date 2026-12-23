using System.Collections.Generic;

using Avalonia.Data.Converters;
using Avalonia.Media;

using PCUsageTracker.Models;

namespace PCUsageTracker.Controls;

public static class AppColors
{
    private static readonly Dictionary<string, IBrush> _brushes = new();

    public static IBrush GetBrush(string processName, bool isMain)
    {
        if (!isMain)
            return Brushes.DarkGray;

        if (_brushes.TryGetValue(processName, out var existing))
            return existing;

        double hue = _brushes.Count * 137.5 % 360;
        var brush = new SolidColorBrush(new HsvColor(1, hue, 0.65, 0.95).ToRgb());
        _brushes[processName] = brush;
        return brush;
    }

    public static readonly IValueConverter UsageToBrush =
        new FuncValueConverter<AppUsage, IBrush>(usage => usage is null ? Brushes.DarkGray : GetBrush(usage.ProcessName, usage.IsMain));
}
