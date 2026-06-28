using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The customer's "track my orders" screen. It lists ONLY the logged-in customer's own orders
/// (newest first) and lets them open any order to see its line items. It is read-only — a
/// customer can watch the status change but cannot edit it (only an Admin changes status).
/// Reuses <see cref="OrderDetailsForm"/> to show the line items.
/// </summary>
public class TrackOrdersForm : Form
{
    private readonly Customer _customer;
    private readonly OrderRepository _orders = new();
    private readonly DataGridView _grid = new();
    private readonly Dictionary<int, Order> _byId = new();

    public TrackOrdersForm(Customer customer)
    {
        _customer = customer;
        BuildUi();
        Load += (_, _) => LoadOrders();
    }

    private void BuildUi()
    {
        BackColor = UiTheme.Background;

        _grid.Dock = DockStyle.Fill;
        UiTheme.StyleGrid(_grid);
        _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) ViewSelected(); };
        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 0, 20, 20), BackColor = UiTheme.Background };
        gridHost.Controls.Add(_grid);
        Controls.Add(gridHost);

        var header = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = UiTheme.Background, Padding = new Padding(20, 16, 20, 0) };
        header.Controls.Add(new Label
        {
            Text = "Track Orders",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(20, 14)
        });

        var btnView = new Button { Text = "View Order", Location = new Point(22, 60), Size = new Size(150, 40) };
        var btnRefresh = new Button { Text = "Refresh", Location = new Point(184, 60), Size = new Size(110, 40) };
        var btnExport = new Button { Text = "Export CSV", Location = new Point(306, 60), Size = new Size(120, 40) };
        UiTheme.StylePrimaryButton(btnView);
        UiTheme.StyleSecondaryButton(btnRefresh);
        UiTheme.StyleSecondaryButton(btnExport);
        btnView.Click += (_, _) => ViewSelected();
        btnRefresh.Click += (_, _) => LoadOrders();
        btnExport.Click += (_, _) => CsvExporter.Export(_grid, "my-orders.csv");
        header.Controls.Add(btnView);
        header.Controls.Add(btnRefresh);
        header.Controls.Add(btnExport);

        Controls.Add(header);
    }

    private void LoadOrders()
    {
        try
        {
            var orders = _orders.GetByCustomer(_customer.Id);
            _byId.Clear();
            foreach (var o in orders)
                _byId[o.Id] = o;

            var rows = orders.Select(o => new OrderRow
            {
                Id = o.Id,
                Date = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                Status = o.Status.ToString(),
                Items = o.Items.Count,
                Total = o.TotalAmount.ToString("0.00")
            }).ToList();

            _grid.DataSource = rows;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            if (_grid.Columns["Id"] is { } c0) { c0.HeaderText = "Order #"; c0.Width = 100; c0.SortMode = DataGridViewColumnSortMode.NotSortable; }
            if (_grid.Columns["Date"] is { } c1) { c1.Width = 180; c1.SortMode = DataGridViewColumnSortMode.NotSortable; }
            if (_grid.Columns["Status"] is { } c2) { c2.Width = 160; c2.SortMode = DataGridViewColumnSortMode.NotSortable; }
            if (_grid.Columns["Items"] is { } c3) { c3.Width = 90; c3.SortMode = DataGridViewColumnSortMode.NotSortable; }
            if (_grid.Columns["Total"] is { } c4) { c4.HeaderText = "Total (Rs.)"; c4.Width = 120; c4.SortMode = DataGridViewColumnSortMode.NotSortable; }
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ViewSelected()
    {
        if (_grid.CurrentRow?.DataBoundItem is not OrderRow dto || !_byId.TryGetValue(dto.Id, out var order))
        {
            MessageBox.Show("Please select an order first.", "No selection",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new OrderDetailsForm(order);
        dialog.ShowDialog();
    }

    private class OrderRow
    {
        public int Id { get; set; }
        public string Date { get; set; } = "";
        public string Status { get; set; } = "";
        public int Items { get; set; }
        public string Total { get; set; } = "";
    }
}
