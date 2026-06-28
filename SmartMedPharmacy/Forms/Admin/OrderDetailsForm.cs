using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// A read-only dialog showing the full details of a single order: its header information and
/// every line item (medicine, quantity, unit price, subtotal) plus the total. Used by both the
/// Admin's Manage Orders screen and (later) the customer's Track Orders screen.
/// </summary>
public class OrderDetailsForm : Form
{
    private readonly Order _order;

    public OrderDetailsForm(Order order)
    {
        _order = order;
        BuildUi();
    }

    private void BuildUi()
    {
        Text = $"Order #{_order.Id}";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = UiTheme.Surface;
        ClientSize = new Size(620, 480);
        Font = UiTheme.BodyFont;

        var header = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = UiTheme.Primary };
        header.Controls.Add(new Label
        {
            Text = $"Order #{_order.Id}",
            ForeColor = UiTheme.TextLight,
            Font = UiTheme.HeadingFont,
            AutoSize = true,
            Location = new Point(20, 14)
        });
        header.Controls.Add(new Label
        {
            Text = $"Customer: {_order.CustomerName}\nDate: {_order.OrderDate:yyyy-MM-dd HH:mm}    Status: {_order.Status}",
            ForeColor = UiTheme.TextLight,
            AutoSize = true,
            Location = new Point(20, 50)
        });
        Controls.Add(header);

        // Items grid.
        var grid = new DataGridView { Dock = DockStyle.Fill };
        UiTheme.StyleGrid(grid);
        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = UiTheme.Surface };
        gridHost.Controls.Add(grid);
        Controls.Add(gridHost);

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = UiTheme.Surface };
        var lblTotal = new Label
        {
            Text = $"Total: Rs. {_order.TotalAmount:0.00}",
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(20, 16)
        };
        var btnClose = new Button { Text = "Close", Size = new Size(120, 38), Location = new Point(480, 12) };
        UiTheme.StyleSecondaryButton(btnClose);
        btnClose.Click += (_, _) => Close();
        footer.Controls.Add(lblTotal);
        footer.Controls.Add(btnClose);
        Controls.Add(footer);

        // Controls added top->bottom->fill, so re-add to get correct stacking order.
        Controls.SetChildIndex(header, 0);

        var rows = _order.Items.Select(i => new ItemRow
        {
            Medicine = i.MedicineNameSnapshot,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice.ToString("0.00"),
            Subtotal = i.Subtotal.ToString("0.00")
        }).ToList();
        grid.DataSource = rows;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        if (grid.Columns["Medicine"] is { } c1) { c1.HeaderText = "Medicine"; c1.Width = 280; }
        if (grid.Columns["Quantity"] is { } c2) { c2.HeaderText = "Qty"; c2.Width = 80; }
        if (grid.Columns["UnitPrice"] is { } c3) { c3.HeaderText = "Unit Price"; c3.Width = 110; }
        if (grid.Columns["Subtotal"] is { } c4) { c4.HeaderText = "Subtotal"; c4.Width = 110; }
    }

    private class ItemRow
    {
        public string Medicine { get; set; } = "";
        public int Quantity { get; set; }
        public string UnitPrice { get; set; } = "";
        public string Subtotal { get; set; } = "";
    }
}
