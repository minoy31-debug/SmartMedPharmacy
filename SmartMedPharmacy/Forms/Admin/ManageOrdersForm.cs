using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The Admin screen for managing all customer orders. Lists every order and lets the Admin
/// change an order's status (Pending → ReadyForPickup → Delivered, or Cancelled) and view its
/// full line items. A safety rule prevents silently changing an order that is already in a
/// final state (Delivered/Cancelled) — it requires an explicit confirmation.
/// </summary>
public class ManageOrdersForm : Form
{
    private readonly OrderRepository _orders = new();
    private readonly PrescriptionRepository _prescriptions = new();
    private readonly DataGridView _grid = new();
    private readonly ComboBox _cboStatus = new();
    private readonly Dictionary<int, Order> _byId = new();

    public ManageOrdersForm()
    {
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

        var header = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = UiTheme.Background, Padding = new Padding(20, 16, 20, 0) };

        header.Controls.Add(new Label
        {
            Text = "Manage Orders",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(20, 14)
        });

        header.Controls.Add(new Label { Text = "Set status:", AutoSize = true, Location = new Point(22, 72) });
        _cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboStatus.Location = new Point(110, 68);
        _cboStatus.Size = new Size(160, 28);
        _cboStatus.DataSource = Enum.GetValues(typeof(OrderStatus));
        header.Controls.Add(_cboStatus);

        var btnUpdate = new Button { Text = "Update Status", Location = new Point(286, 64), Size = new Size(150, 40) };
        var btnView = new Button { Text = "View Order", Location = new Point(448, 64), Size = new Size(130, 40) };
        var btnRefresh = new Button { Text = "Refresh", Location = new Point(590, 64), Size = new Size(110, 40) };
        UiTheme.StylePrimaryButton(btnUpdate);
        UiTheme.StyleSecondaryButton(btnView);
        UiTheme.StyleSecondaryButton(btnRefresh);
        btnUpdate.Click += (_, _) => UpdateStatus();
        btnView.Click += (_, _) => ViewSelected();
        btnRefresh.Click += (_, _) => LoadOrders();
        header.Controls.Add(btnUpdate);
        header.Controls.Add(btnView);
        header.Controls.Add(btnRefresh);

        Controls.Add(header);
    }

    private void LoadOrders()
    {
        try
        {
            var all = _orders.GetAll();
            _byId.Clear();
            foreach (var o in all)
                _byId[o.Id] = o;

            var rows = all.Select(o => new OrderRow
            {
                Id = o.Id,
                Customer = o.CustomerName ?? "",
                Date = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                Status = o.Status.ToString(),
                Items = o.Items.Count,
                Total = o.TotalAmount.ToString("0.00")
            }).ToList();

            _grid.DataSource = rows;
            ConfigureColumns();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConfigureColumns()
    {
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        if (_grid.Columns["Id"] is { } id) { id.HeaderText = "Order #"; id.Visible = true; id.Width = 90; id.SortMode = DataGridViewColumnSortMode.NotSortable; }
        SetCol("Customer", "Customer", 220);
        SetCol("Date", "Date", 150);
        SetCol("Status", "Status", 140);
        SetCol("Items", "Items", 80);
        SetCol("Total", "Total (Rs.)", 110);
    }

    private void SetCol(string name, string header, int width)
    {
        if (_grid.Columns[name] is { } c)
        {
            c.HeaderText = header;
            c.Width = width;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
        }
    }

    /// <summary>Changes the selected order's status, guarding against silent final-state changes.</summary>
    private void UpdateStatus()
    {
        if (!TryGetSelected(out var order)) return;

        var newStatus = (OrderStatus)_cboStatus.SelectedItem!;
        if (newStatus == order.Status)
        {
            MessageBox.Show($"This order is already {newStatus}.", "No change",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // A prescription order cannot be marked "ready for pickup" until its prescription is approved.
        if (newStatus == OrderStatus.ReadyForPickup && order.PrescriptionFilePath is not null
            && !IsPrescriptionApproved(order))
        {
            MessageBox.Show(
                "This order has a prescription that has not been approved yet.\n" +
                "Approve it in the Prescriptions screen before marking the order ready for pickup.",
                "Prescription not approved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // The Order model refuses to change a final (Delivered/Cancelled) order unless forced.
        bool changed = order.UpdateStatus(newStatus);
        if (!changed)
        {
            var confirm = MessageBox.Show(
                $"This order is {order.Status}, which is normally final. Are you sure you want to change it to {newStatus}?",
                "Confirm status change", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            order.UpdateStatus(newStatus, forceOverrideFinalState: true);
        }

        try
        {
            _orders.UpdateStatus(order.Id, order.Status);
            LoadOrders();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ViewSelected()
    {
        if (!TryGetSelected(out var order)) return;
        using var dialog = new OrderDetailsForm(order);
        dialog.ShowDialog();
    }

    /// <summary>True if this order has an approved prescription covering one of its line items.</summary>
    private bool IsPrescriptionApproved(Order order)
    {
        var orderItemIds = order.Items.Select(i => i.Id).ToHashSet();
        return _prescriptions.GetAll().Any(p =>
            p.OrderItemId.HasValue &&
            orderItemIds.Contains(p.OrderItemId.Value) &&
            p.Status == PrescriptionStatus.Approved);
    }

    private bool TryGetSelected(out Order order)
    {
        order = null!;
        if (_grid.CurrentRow?.DataBoundItem is OrderRow dto && _byId.TryGetValue(dto.Id, out var o))
        {
            order = o;
            return true;
        }
        MessageBox.Show("Please select an order first.", "No selection",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    private class OrderRow
    {
        public int Id { get; set; }
        public string Customer { get; set; } = "";
        public string Date { get; set; } = "";
        public string Status { get; set; } = "";
        public int Items { get; set; }
        public string Total { get; set; } = "";
    }
}
