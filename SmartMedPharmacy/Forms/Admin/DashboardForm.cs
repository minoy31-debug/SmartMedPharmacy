using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Common.Charts;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;
using SmartMedPharmacy.Services;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The Admin / Super Admin landing screen. It shows four "at a glance" figures (this month's
/// sales, number of medicines, active orders, items needing attention) and three charts drawn
/// from live data: Revenue by Month, Sales by Product, and Stock by Item — plus a short list of
/// the medicines that are low on stock or expiring soon.
/// </summary>
public class DashboardForm : Form
{
    private readonly MedicineRepository _medicines = new();
    private readonly OrderRepository _orders = new();
    private readonly SettingsService _settings = new();
    private readonly DashboardStatsService _stats = new();

    private readonly FlowLayoutPanel _cards = new();
    private readonly DataGridView _attention = new();

    // The three charts.
    private readonly BarChart _revenueChart = new() { Title = "Revenue by Month (Rs.)", Direction = BarChart.Orientation.Vertical, Dock = DockStyle.Fill };
    private readonly PieChart _salesChart = new() { Title = "Sales by Product (Rs.)", Dock = DockStyle.Fill };
    private readonly BarChart _stockChart = new() { Title = "Stock by Item", Direction = BarChart.Orientation.Horizontal, Dock = DockStyle.Fill };

    public DashboardForm()
    {
        BuildUi();
        Load += (_, _) => LoadData();
    }

    private void BuildUi()
    {
        BackColor = UiTheme.Background;

        // Charts + attention list fill the area below the cards (a 2x2 grid).
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(12, 0, 12, 12),
            BackColor = UiTheme.Background
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        grid.Controls.Add(Card(_revenueChart), 0, 0);
        grid.Controls.Add(Card(_salesChart), 1, 0);
        grid.Controls.Add(Card(_stockChart), 0, 1);
        grid.Controls.Add(Card(BuildAttentionPanel()), 1, 1);
        Controls.Add(grid);

        // Header with the title and the four stat cards (added last so it docks above the grid).
        var header = new Panel { Dock = DockStyle.Top, Height = 200, BackColor = UiTheme.Background, Padding = new Padding(20, 16, 20, 0) };
        header.Controls.Add(new Label
        {
            Text = "Dashboard",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(20, 14)
        });

        _cards.Location = new Point(22, 64);
        _cards.Size = new Size(1200, 120);
        _cards.FlowDirection = FlowDirection.LeftToRight;
        _cards.WrapContents = false;
        header.Controls.Add(_cards);

        Controls.Add(header);
    }

    /// <summary>Wraps a control in a white, bordered "card" panel for the dashboard grid.</summary>
    private static Panel Card(Control inner)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            BackColor = UiTheme.Surface,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(6)
        };
        inner.Dock = DockStyle.Fill;
        card.Controls.Add(inner);
        return card;
    }

    private Panel BuildAttentionPanel()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.Surface };
        UiTheme.StyleGrid(_attention);
        _attention.Dock = DockStyle.Fill;
        panel.Controls.Add(_attention);
        panel.Controls.Add(new Label
        {
            Text = "  Needs attention (low stock or expiring soon)",
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = UiTheme.TextDark,
            TextAlign = ContentAlignment.MiddleLeft
        });
        return panel;
    }

    private void LoadData()
    {
        try
        {
            int threshold = _settings.GetExpiryWarningDays();
            var medicines = _medicines.GetAll();
            var orders = _orders.GetAll();

            DateTime monthStart = new(DateTime.Now.Year, DateTime.Now.Month, 1);
            decimal salesThisMonth = orders
                .Where(o => o.OrderDate >= monthStart && o.Status != OrderStatus.Cancelled)
                .Sum(o => o.TotalAmount);

            int activeOrders = orders.Count(o =>
                o.Status is OrderStatus.Pending or OrderStatus.ReadyForPickup);

            var needsAttention = medicines
                .Where(m => m.IsLowStock() || m.IsExpiringSoon(threshold))
                .OrderBy(m => m.Name)
                .ToList();

            // Stat cards.
            _cards.Controls.Clear();
            _cards.Controls.Add(MakeCard("Sales this month", $"Rs. {salesThisMonth:0.00}", UiTheme.Primary));
            _cards.Controls.Add(MakeCard("Medicines", medicines.Count.ToString(), UiTheme.PrimaryDark));
            _cards.Controls.Add(MakeCard("Active orders", activeOrders.ToString(), Color.FromArgb(2, 119, 189)));
            _cards.Controls.Add(MakeCard("Need attention", needsAttention.Count.ToString(), UiTheme.Danger));

            // Charts — set their data then ask them to repaint.
            _revenueChart.Data = _stats.GetRevenueByMonth(6);
            _salesChart.Data = _stats.GetSalesByProduct(6);
            _stockChart.Data = _stats.GetStockByItem(6);
            _revenueChart.Invalidate();
            _salesChart.Invalidate();
            _stockChart.Invalidate();

            // Attention list.
            var rows = needsAttention.Select(m => new AttentionRow
            {
                Name = m.Name,
                Stock = m.StockQuantity,
                Expiry = m.ExpiryDate?.ToString("yyyy-MM-dd") ?? "-",
                Reason = string.Join(", ",
                    new[]
                    {
                        m.IsLowStock() ? "Low stock" : null,
                        m.IsExpiringSoon(threshold) ? "Expiring soon" : null
                    }.Where(r => r is not null))
            }).ToList();

            _attention.DataSource = rows;
            _attention.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            if (_attention.Columns["Name"] is { } c1) { c1.HeaderText = "Medicine"; c1.Width = 200; }
            if (_attention.Columns["Stock"] is { } c2) { c2.Width = 70; }
            if (_attention.Columns["Expiry"] is { } c3) { c3.Width = 110; }
            if (_attention.Columns["Reason"] is { } c4) { c4.HeaderText = "Reason"; c4.Width = 180; }
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Creates one coloured "stat card" panel with a big value and a caption.</summary>
    private static Panel MakeCard(string caption, string value, Color color)
    {
        var card = new Panel { Size = new Size(250, 110), Margin = new Padding(0, 0, 16, 0), BackColor = color };
        card.Controls.Add(new Label
        {
            Text = value,
            ForeColor = UiTheme.TextLight,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 18)
        });
        card.Controls.Add(new Label
        {
            Text = caption,
            ForeColor = UiTheme.TextLight,
            Font = new Font("Segoe UI", 11F),
            AutoSize = true,
            Location = new Point(18, 72)
        });
        return card;
    }

    private class AttentionRow
    {
        public string Name { get; set; } = "";
        public int Stock { get; set; }
        public string Expiry { get; set; } = "";
        public string Reason { get; set; } = "";
    }
}
