using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace GenshinLauncher.WinUI;

/// <summary>
/// Wrap layout for cards with different widths and heights. Small plugin
/// cards keep their own height; a hotkey card spans two columns naturally.
/// </summary>
public sealed class VariableWrapPanel : Panel
{
    public double ItemWidth { get; set; } = 228;
    public double ColumnSpacing { get; set; } = 8;
    public double RowSpacing { get; set; } = 8;

    protected override Size MeasureOverride(Size availableSize)
    {
        var limit = double.IsInfinity(availableSize.Width) || availableSize.Width <= 0
            ? double.MaxValue
            : availableSize.Width;
        var x = 0.0;
        var rowHeight = 0.0;
        var totalHeight = 0.0;
        var maxRowWidth = 0.0;
        var hasRow = false;

        foreach (var child in Children)
        {
            child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            var width = child.DesiredSize.Width > 0 ? child.DesiredSize.Width : ItemWidth;
            var height = child.DesiredSize.Height;

            if (hasRow && x + width > limit)
            {
                totalHeight += rowHeight + RowSpacing;
                maxRowWidth = Math.Max(maxRowWidth, x - ColumnSpacing);
                x = 0;
                rowHeight = 0;
            }
            x += width + ColumnSpacing;
            rowHeight = Math.Max(rowHeight, height);
            hasRow = true;
        }

        if (hasRow)
        {
            totalHeight += rowHeight;
            maxRowWidth = Math.Max(maxRowWidth, x - ColumnSpacing);
        }

        var measuredWidth = double.IsInfinity(availableSize.Width) ? maxRowWidth : availableSize.Width;
        return new Size(measuredWidth, totalHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var limit = finalSize.Width <= 0 ? double.MaxValue : finalSize.Width;
        var x = 0.0;
        var y = 0.0;
        var rowHeight = 0.0;
        var hasRow = false;

        foreach (var child in Children)
        {
            var width = child.DesiredSize.Width > 0 ? child.DesiredSize.Width : ItemWidth;
            var height = child.DesiredSize.Height;

            if (hasRow && x + width > limit)
            {
                y += rowHeight + RowSpacing;
                x = 0;
                rowHeight = 0;
            }
            child.Arrange(new Rect(x, y, width, height));
            x += width + ColumnSpacing;
            rowHeight = Math.Max(rowHeight, height);
            hasRow = true;
        }
        return finalSize;
    }
}
