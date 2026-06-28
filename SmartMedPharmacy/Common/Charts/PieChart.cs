using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartMedPharmacy.Common.Charts;

/// <summary>
/// A simple pie chart drawn by hand with GDI+. Each slice's angle is proportional to its share
/// of the total. A legend on the right lists each label with its percentage. You give it a title
/// and a list of (label, value) pairs.
/// </summary>
public class PieChart : Control
{
    public string Title { get; set; } = "";
    public List<(string Label, double Value)> Data { get; set; } = new();

    private readonly Font _titleFont = new("Segoe UI", 11F, FontStyle.Bold);
    private readonly Font _legendFont = new("Segoe UI", 8.5F);

    public PieChart()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = Color.White;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        g.DrawString(Title, _titleFont, Brushes.Black, 12, 8);

        double total = Data.Sum(d => d.Value);
        if (Data.Count == 0 || total <= 0)
        {
            g.DrawString("No data yet", _legendFont, Brushes.Gray, 16, 40);
            return;
        }

        const int top = 40, margin = 14;
        // The pie occupies a square on the left; the legend takes the right side.
        int pieSize = Math.Min(Height - top - margin, (Width - margin * 2) / 2);
        if (pieSize <= 10) return;
        var pieRect = new Rectangle(margin, top, pieSize, pieSize);

        // Draw the slices.
        float startAngle = 0f;
        for (int i = 0; i < Data.Count; i++)
        {
            float sweep = (float)(Data[i].Value / total * 360.0);
            using var brush = new SolidBrush(ChartColors.ForIndex(i));
            g.FillPie(brush, pieRect, startAngle, sweep);
            startAngle += sweep;
        }

        // Draw the legend.
        int legendX = margin + pieSize + 20;
        int legendY = top + 4;
        for (int i = 0; i < Data.Count; i++)
        {
            using var brush = new SolidBrush(ChartColors.ForIndex(i));
            g.FillRectangle(brush, legendX, legendY + 2, 14, 14);

            double percent = Data[i].Value / total * 100.0;
            string text = $"{Truncate(Data[i].Label, Width - legendX - 70)}  ({percent:0}%)";
            g.DrawString(text, _legendFont, Brushes.Black, legendX + 20, legendY);
            legendY += 24;
        }
    }

    private string Truncate(string text, double maxPixels)
    {
        using var g = CreateGraphics();
        if (maxPixels <= 0 || g.MeasureString(text, _legendFont).Width <= maxPixels) return text;
        while (text.Length > 1 && g.MeasureString(text + "…", _legendFont).Width > maxPixels)
            text = text[..^1];
        return text + "…";
    }
}
