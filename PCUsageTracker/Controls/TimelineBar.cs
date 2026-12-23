using System;
using System.Collections.Generic;
using System.Linq;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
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
            double x = block.Start.TimeOfDay / TimeSpan.FromDays(1) * Bounds.Width;
            double width = (block.End - block.Start) / TimeSpan.FromDays(1) * Bounds.Width;
            context.FillRectangle(AppColors.GetBrush(block.ProcessName, block.IsMain), new Rect(x, 0, width, Bounds.Height));
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (Blocks is not { Count: > 0 } blocks)
        {
            ToolTip.SetTip(this, null);
            return;
        }

        double x = e.GetPosition(this).X;
        DateTime dayStart = blocks[0].Start.Date;

        DateTime time = dayStart.AddDays(x / Bounds.Width);
        TimelineBlock? block = blocks.FirstOrDefault(b => time >= b.Start && time < b.End);

        ToolTip.SetTip(this, block is null ? null : $"{block.ProcessName}, {block.Start:HH:mm} - {block.End:HH:mm}");
    }
}
