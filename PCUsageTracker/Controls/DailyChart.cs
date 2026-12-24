using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

using PCUsageTracker.Models;

namespace PCUsageTracker.Controls;

public class DailyChart : Control
{
    public static readonly StyledProperty<IReadOnlyList<DayUsage>?> DaysProperty =
        AvaloniaProperty.Register<DailyChart, IReadOnlyList<DayUsage>?>(nameof(Days));
    public IReadOnlyList<DayUsage>? Days
    {
        get => GetValue(DaysProperty);
        set => SetValue(DaysProperty, value);
    }

    static DailyChart() => AffectsRender<DailyChart>(DaysProperty);

    public override void Render(DrawingContext context)
    {
        context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));
        if (Days is not { Count: > 0 } days) return;

        long max = days.Max(d => d.Segments.Sum(s => s.Total.Ticks));
        if (max == 0) return;
        const double labelHeight = 18;
        double chartHeight = Bounds.Height - labelHeight;
        double slot = Bounds.Width / days.Count;
        double barWidth = slot * 0.6;

        for (int i = 0; i < days.Count; i++)
        {
            double x = i * slot + (slot - barWidth) / 2;
            double y = chartHeight;   // start at the bottom

            foreach (var segment in days[i].Segments)
            {
                double height = (double)segment.Total.Ticks / max * chartHeight;
                y -= height;
                context.FillRectangle(AppColors.GetBrush(segment.ColorIndex), new Rect(x, y, barWidth, height));                                                                                            // your part: move y, then draw the rectangle
            }

            int dayNumber = days[i].Day.Day;
            bool isWeek = days.Count <= 7;
            bool showLabel = isWeek || dayNumber == 1 || dayNumber % 5 == 0;
            if (showLabel)
            {
                string label = isWeek
                                ? days[i].Day.ToString("ddd")
                                : dayNumber.ToString();

                var text = new FormattedText(label, CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight, Typeface.Default, 10, Brushes.Gray);

                context.DrawText(text, new Point(i * slot + (slot - text.Width) / 2, chartHeight + 3));
            }

        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (Days is not { Count: > 0 } days)
        {
            ToolTip.SetTip(this, null);
            return;
        }

        double x = e.GetPosition(this).X;
        double slot = Bounds.Width / days.Count;
        int index = Math.Clamp((int)(x / slot), 0, days.Count - 1);
        var day = days[index];

        if (day.Segments.Count == 0)
        {
            ToolTip.SetTip(this, null);
            return;
        }

        var total = TimeSpan.FromTicks(day.Segments.Sum(s => s.Total.Ticks));
        var lines = day.Segments.Reverse().Select(s => $"{s.Name} {s.Total:hh\\:mm}");

        ToolTip.SetTip(this, $"{day.Day:ddd, d MMM} - {total:hh\\:mm}\n{string.Join("\n", lines)}");
    }
}
