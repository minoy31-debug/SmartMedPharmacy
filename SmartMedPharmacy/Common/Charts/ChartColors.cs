using System.Drawing;

namespace SmartMedPharmacy.Common.Charts;

/// <summary>
/// A shared set of distinct, pleasant colours the charts cycle through for their bars and pie
/// slices. Keeping them in one place means every chart in the app looks consistent.
/// </summary>
public static class ChartColors
{
    public static readonly Color[] Palette =
    {
        Color.FromArgb(0, 137, 123),    // teal (matches the app)
        Color.FromArgb(2, 119, 189),    // blue
        Color.FromArgb(255, 152, 0),    // orange
        Color.FromArgb(124, 179, 66),   // green
        Color.FromArgb(171, 71, 188),   // purple
        Color.FromArgb(239, 83, 80),    // red
        Color.FromArgb(255, 193, 7),    // amber
        Color.FromArgb(38, 166, 154)    // light teal
    };

    /// <summary>Returns a palette colour for the given index, wrapping around if needed.</summary>
    public static Color ForIndex(int index) => Palette[index % Palette.Length];
}
