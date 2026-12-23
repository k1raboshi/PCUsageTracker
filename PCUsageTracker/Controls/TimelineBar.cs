using System;
using System.Collections.Generic;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

using PCUsageTracker.Models;

namespace PCUsageTracker.Controls;

public class TimelineBar : Control
{
    public static readonly StyledProperty<IReadOnlyList<TimelineBlock>?> BlocksProperty =
        AvaloniaProperty.Register<TimelineBar, IReadOnlyList<TimelineBlock>?>(nameof(Blocks));

    public IReadOnlyList<TimelineBlock>? Blocks
    {
        get => GetValue(BlocksProperty);
        set => SetValue(BlocksProperty, value);
    }

    public TimelineBar()
    {
        RenderOptions.SetEdgeMode(this, EdgeMode.Aliased);
    }

    static TimelineBar() => AffectsRender<TimelineBar>(BlocksProperty);

    public override void Render(DrawingContext context)
    {
        context.FillRectangle(Brushes.DimGray, new Rect(Bounds.Size));
        if (Blocks is null) return;

        foreach (var block in Blocks)
        {
            double x = block.Start.TimeOfDay / TimeSpan.FromDays(1) * Bounds.Width;      // your part
            double width = (block.End - block.Start) / TimeSpan.FromDays(1) * Bounds.Width;  // your part
            context.FillRectangle(AppColors.GetBrush(block.ProcessName, block.IsMain), new Rect(x, 0, width, Bounds.Height));
        }
    }
}
