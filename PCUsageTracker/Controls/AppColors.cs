using Avalonia.Data.Converters;
using Avalonia.Media;

using PCUsageTracker.Models;

namespace PCUsageTracker.Controls;

public static class AppColors
{

    public static IBrush GetBrush(int? colorIndex)
    {
        if (colorIndex is not { } index) return Brushes.DarkGray;
        double hue = index * 137.5 % 360;
        return new SolidColorBrush(new HsvColor(1, hue, 0.65, 0.95).ToRgb());
    }

    public static readonly IValueConverter UsageToBrush =
        new FuncValueConverter<AppUsage, IBrush>(usage => GetBrush(usage is { IsMain: true } ? usage.ColorIndex : null));
}
