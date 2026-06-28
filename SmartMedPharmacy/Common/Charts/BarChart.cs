using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartMedPharmacy.Common.Charts;

/// <summary>
/// A simple bar chart drawn by hand with GDI+ (no external charting library). It can draw the
/// bars vertically (good for short labels like months) or horizontally (good for long labels
/// like product names). You give it a title and a list of (label, value) pairs and it draws
/// itself whenever Windows asks it to repaint.
/// </summary>
public class BarChart : Control
{
    public enum Orientation { Vertical, Horizontal }

    /// <summary>Heading shown at the top of the chart.</summary>
    public string Title { get; set; } = "";

    /// <summary>The data to plot: each item is a bar with a label and a value.</summary>
    public List<(string Label, double Value)> Data { get; set; } = new();

    /// <summary>Whether bars run up the page or across it.</summary>
    public Orientation Direction { get; set; } = Orientation.Vertical;

    /// <summary>How each value is formatted on the chart (e.g. "{0:0}" or "Rs. {0:0}").</summary>
    public string ValueFormat { get; set; } = "{0:0}";

    private readonly Font _titleFont = new("Segoe UI", 11F, FontStyle.Bold);
    private readonly Font _labelFont = new("Segoe UI", 8.5F);

    public BarChart()
    {
        // These styles make custom painting smooth and flicker-free.
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = Color.White;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        // Title.
        g.DrawString(Title, _titleFont, Brushes.Black, 12, 8);

        // No data? Say so and stop.
        if (Data.Count == 0 || Data.All(d => d.Value <= 0))
        {
            g.DrawString("No data yet", _labelFont, Brushes.Gray, 16, 40);
            return;
        }

        if (Direction == Orientation.Vertical)
            DrawVertical(g);
        else
            DrawHorizontal(g);
    }

    private void DrawVertical(Graphics g)
    {
        const int left = 45, right = 15, top = 40, bottom = 45;
        int plotW = Width - left - right;
        int plotH = Height - top - bottom;
        if (plotW <= 0 || plotH <= 0) return;

        double max = Data.Max(d => d.Value);
        int baseY = top + plotH;
        double slot = (double)plotW / Data.Count;
        float barWidth = (float)(slot * 0.6);

        using var axisPen = new Pen(Color.FromArgb(210, 210, 210));
        g.DrawLine(axisPen, left, baseY, left + plotW, baseY);   // baseline

        for (int i = 0; i < Data.Count; i++)
        {
            var (label, value) = Data[i];
            float barHeight = (float)(value / max * (plotH - 18));
            float x = (float)(left + i * slot + (slot - barWidth) / 2);
            float y = baseY - barHeight;

            using var brush = new SolidBrush(ChartColors.ForIndex(i));
            g.FillRectangle(brush, x, y, barWidth, barHeight);

            // Value above the bar, label below the baseline.
            DrawCentered(g, string.Format(ValueFormat, value), _labelFont, Brushes.Black, x + barWidth / 2, y - 14);
            DrawCentered(g, Truncate(label, slot), _labelFont, Brushes.DimGray, x + barWidth / 2, baseY + 4);
        }
    }

    private void DrawHorizontal(Graphics g)
    {
        const int left = 130, right = 55, top = 40, bottom = 15;
        int plotW = Width - left - right;
        int plotH = Height - top - bottom;
        if (plotW <= 0 || plotH <= 0) return;

        double max = Data.Max(d => d.Value);
        double slot = (double)plotH / Data.Count;
        float barHeight = (float)(slot * 0.6);

        using var axisPen = new Pen(Color.FromArgb(210, 210, 210));
        g.DrawLine(axisPen, left, top, left, top + plotH);   // axis

        var rightFmt = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        var leftFmt = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

        for (int i = 0; i < Data.Count; i++)
        {
            var (label, value) = Data[i];
            float barLen = (float)(value / max * plotW);
            float y = (float)(top + i * slot + (slot - barHeight) / 2);

            using var brush = new SolidBrush(ChartColors.ForIndex(i));
            g.FillRectangle(brush, left, y, barLen, barHeight);

            // Label to the left of the axis, value to the right of the bar.
            g.DrawString(Truncate(label, left - 6), _labelFont, Brushes.DimGray,
                new RectangleF(0, y, left - 8, barHeight), leftFmt);
            g.DrawString(string.Format(ValueFormat, value), _labelFont, Brushes.Black,
                new RectangleF(left + barLen + 4, y, right - 4, barHeight),
                new StringFormat { LineAlignment = StringAlignment.Center });
        }
    }

    private static void DrawCentered(Graphics g, string text, Font font, Brush brush, float centerX, float y)
    {
        SizeF size = g.MeasureString(text, font);
        g.DrawString(text, font, brush, centerX - size.Width / 2, y);
    }

    /// <summary>Shortens a label with an ellipsis if it is wider than the space available.</summary>
    private string Truncate(string text, double maxPixels)
    {
        using var g = CreateGraphics();
        if (g.MeasureString(text, _labelFont).Width <= maxPixels) return text;
        while (text.Length > 1 && g.MeasureString(text + "…", _labelFont).Width > maxPixels)
            text = text[..^1];
        return text + "…";
    }
}
