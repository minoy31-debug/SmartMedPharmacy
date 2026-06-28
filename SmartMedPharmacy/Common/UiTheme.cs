using System.Drawing;
using System.Windows.Forms;

namespace SmartMedPharmacy.Common;

/// <summary>
/// A single place that defines the app's colours, fonts and a few control "stylers". Every
/// form uses these so the whole application looks like one product (a UI-design mark), and a
/// colour can be changed in one spot rather than on every form.
/// </summary>
public static class UiTheme
{
    // --- Colour palette (a calm medical teal) ---
    public static readonly Color Primary = Color.FromArgb(0, 137, 123);      // teal
    public static readonly Color PrimaryDark = Color.FromArgb(0, 105, 92);   // darker teal (hover)
    public static readonly Color Sidebar = Color.FromArgb(38, 50, 56);       // dark slate
    public static readonly Color SidebarHover = Color.FromArgb(55, 71, 79);
    public static readonly Color Background = Color.FromArgb(245, 245, 245);  // light grey page
    public static readonly Color Surface = Color.White;
    public static readonly Color TextDark = Color.FromArgb(33, 33, 33);
    public static readonly Color TextLight = Color.White;
    public static readonly Color Danger = Color.FromArgb(198, 40, 40);        // red (logout/delete)
    public static readonly Color Warning = Color.FromArgb(255, 241, 138);      // yellow  (low stock rows)
    public static readonly Color WarningStrong = Color.FromArgb(255, 191, 140); // orange (expiring-soon rows)

    // --- Fonts ---
    public static readonly Font TitleFont = new("Segoe UI", 20F, FontStyle.Bold);
    public static readonly Font HeadingFont = new("Segoe UI", 14F, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 10F, FontStyle.Regular);
    public static readonly Font ButtonFont = new("Segoe UI", 10F, FontStyle.Bold);

    /// <summary>Styles a button as the main "call to action" (filled teal).</summary>
    public static void StylePrimaryButton(Button button)
    {
        button.BackColor = Primary;
        button.ForeColor = TextLight;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = PrimaryDark;
        button.Font = ButtonFont;
        button.Cursor = Cursors.Hand;
        button.Height = 40;
    }

    /// <summary>Styles a button as a secondary action (outlined).</summary>
    public static void StyleSecondaryButton(Button button)
    {
        button.BackColor = Surface;
        button.ForeColor = Primary;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Primary;
        button.FlatAppearance.BorderSize = 1;
        button.Font = ButtonFont;
        button.Cursor = Cursors.Hand;
        button.Height = 40;
    }

    /// <summary>Styles a destructive button (red).</summary>
    public static void StyleDangerButton(Button button)
    {
        button.BackColor = Danger;
        button.ForeColor = TextLight;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Font = ButtonFont;
        button.Cursor = Cursors.Hand;
        button.Height = 36;
    }

    /// <summary>
    /// Gives a DataGridView a clean, consistent look used across every management screen:
    /// teal header, read-only full-row selection, alternating row shading, no clutter.
    /// </summary>
    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.Font = BodyFont;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Primary;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextLight;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 40;
        grid.RowTemplate.Height = 32;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 250, 249);
        grid.DefaultCellStyle.SelectionBackColor = Primary;
        grid.DefaultCellStyle.SelectionForeColor = TextLight;
        grid.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
        grid.GridColor = Color.FromArgb(224, 224, 224);
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
    }
}
