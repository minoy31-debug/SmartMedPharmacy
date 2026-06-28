using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;
using SmartMedPharmacy.Services;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The Admin screen for managing the medicine inventory. Lists every medicine and offers
/// Add / Edit / Delete (each edit goes through <see cref="MedicineEditForm"/>). Rows are
/// colour-highlighted when the medicine is low on stock or expiring soon, so the Admin can
/// spot problems at a glance. This is one of the highest-weighted features in the brief.
/// </summary>
public class ManageMedicinesForm : Form
{
    private readonly MedicineRepository _medicines = new();
    private readonly SettingsService _settings = new();
    private readonly DataGridView _grid = new();

    // Keeps the full Medicine object for each row id, so we can run IsLowStock()/IsExpiringSoon()
    // and open the editor without another database trip.
    private readonly Dictionary<int, Medicine> _byId = new();
    private int _expiryThresholdDays = SettingsService.DefaultExpiryWarningDays;

    public ManageMedicinesForm()
    {
        BuildUi();
        Load += (_, _) => LoadMedicines();
    }

    private void BuildUi()
    {
        BackColor = UiTheme.Background;

        _grid.Dock = DockStyle.Fill;
        UiTheme.StyleGrid(_grid);
        _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditSelected(); };
        // Colour each cell based on the medicine behind its row (reliable per-paint colouring).
        _grid.CellFormatting += Grid_CellFormatting;
        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 0, 20, 20), BackColor = UiTheme.Background };
        gridHost.Controls.Add(_grid);
        Controls.Add(gridHost);

        var header = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = UiTheme.Background, Padding = new Padding(20, 16, 20, 0) };

        header.Controls.Add(new Label
        {
            Text = "Manage Medicines",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(20, 14)
        });

        var btnAdd = new Button { Text = "+ Add Medicine", Location = new Point(22, 60), Size = new Size(150, 40) };
        var btnEdit = new Button { Text = "Edit", Location = new Point(184, 60), Size = new Size(80, 40) };
        var btnRestock = new Button { Text = "Restock", Location = new Point(276, 60), Size = new Size(110, 40) };
        var btnDelete = new Button { Text = "Delete", Location = new Point(398, 60), Size = new Size(80, 40) };
        var btnRefresh = new Button { Text = "Refresh", Location = new Point(490, 60), Size = new Size(90, 40) };
        UiTheme.StylePrimaryButton(btnAdd);
        UiTheme.StyleSecondaryButton(btnEdit);
        UiTheme.StylePrimaryButton(btnRestock);
        UiTheme.StyleDangerButton(btnDelete);
        UiTheme.StyleSecondaryButton(btnRefresh);
        btnDelete.Height = 40;
        btnAdd.Click += (_, _) => AddMedicine();
        btnEdit.Click += (_, _) => EditSelected();
        btnRestock.Click += (_, _) => RestockSelected();
        btnDelete.Click += (_, _) => DeleteSelected();
        btnRefresh.Click += (_, _) => LoadMedicines();
        header.Controls.Add(btnAdd);
        header.Controls.Add(btnEdit);
        header.Controls.Add(btnRestock);
        header.Controls.Add(btnDelete);
        header.Controls.Add(btnRefresh);

        // Colour legend so the highlighting is self-explanatory.
        var legendLow = new Panel { BackColor = UiTheme.Warning, Size = new Size(16, 16), Location = new Point(600, 70) };
        var legendLowText = new Label { Text = "Low stock", AutoSize = true, Location = new Point(620, 70) };
        var legendExp = new Panel { BackColor = UiTheme.WarningStrong, Size = new Size(16, 16), Location = new Point(715, 70) };
        var legendExpText = new Label { Text = "Expiring soon", AutoSize = true, Location = new Point(735, 70) };
        header.Controls.Add(legendLow);
        header.Controls.Add(legendLowText);
        header.Controls.Add(legendExp);
        header.Controls.Add(legendExpText);

        Controls.Add(header);
    }

    private void LoadMedicines()
    {
        try
        {
            _expiryThresholdDays = _settings.GetExpiryWarningDays();
            List<Medicine> all = _medicines.GetAll();

            _byId.Clear();
            foreach (var m in all)
                _byId[m.Id] = m;

            var rows = all.Select(m => new MedicineRow
            {
                Id = m.Id,
                Name = m.Name,
                Category = m.CategoryName ?? "",
                Dosage = m.Dosage ?? "",
                Price = m.Price.ToString("0.00"),
                Stock = m.StockQuantity,
                Supplier = m.SupplierName ?? "",
                Expiry = m.ExpiryDate?.ToString("yyyy-MM-dd") ?? "",
                Prescription = m.RequiresPrescription ? "Yes" : "No"
            }).ToList();

            _grid.DataSource = rows;
            ConfigureColumns();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Colours a cell's background based on the medicine behind its row: orange when the
    /// medicine is expiring soon, yellow when it is low on stock. Runs for every visible cell
    /// as the grid paints, so the highlighting stays correct after scrolling or refreshing.
    /// </summary>
    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _grid.Rows.Count)
            return;
        if (_grid.Rows[e.RowIndex].DataBoundItem is not MedicineRow dto || !_byId.TryGetValue(dto.Id, out var med))
            return;

        if (med.IsExpiringSoon(_expiryThresholdDays))
            e.CellStyle.BackColor = UiTheme.WarningStrong;
        else if (med.IsLowStock())
            e.CellStyle.BackColor = UiTheme.Warning;
    }

    private void ConfigureColumns()
    {
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        if (_grid.Columns["Id"] is { } id) id.Visible = false;
        SetCol("Name", "Name", 200);
        SetCol("Category", "Category", 120);
        SetCol("Dosage", "Dosage", 110);
        SetCol("Price", "Price (Rs.)", 90);
        SetCol("Stock", "Stock", 70);
        SetCol("Supplier", "Supplier", 170);
        SetCol("Expiry", "Expiry", 100);
        SetCol("Prescription", "Prescription", 110);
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

    private void AddMedicine()
    {
        using var dialog = new MedicineEditForm();
        if (dialog.ShowDialog() == DialogResult.OK)
            LoadMedicines();
    }

    private void EditSelected()
    {
        if (!TryGetSelected(out var medicine)) return;
        using var dialog = new MedicineEditForm(medicine);
        if (dialog.ShowDialog() == DialogResult.OK)
            LoadMedicines();
    }

    /// <summary>Opens the Restock dialog for the selected medicine and reloads on success.</summary>
    private void RestockSelected()
    {
        if (!TryGetSelected(out var medicine)) return;
        using var dialog = new RestockForm(medicine);
        if (dialog.ShowDialog() == DialogResult.OK)
            LoadMedicines();
    }

    private void DeleteSelected()
    {
        if (!TryGetSelected(out var medicine)) return;

        var confirm = MessageBox.Show(
            $"Delete \"{medicine.Name}\"? This cannot be undone.",
            "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirm != DialogResult.Yes) return;

        try
        {
            _medicines.Delete(medicine.Id);
            LoadMedicines();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Gets the Medicine behind the selected row, or shows a prompt if none selected.</summary>
    private bool TryGetSelected(out Medicine medicine)
    {
        medicine = null!;
        if (_grid.CurrentRow?.DataBoundItem is MedicineRow dto && _byId.TryGetValue(dto.Id, out var m))
        {
            medicine = m;
            return true;
        }
        MessageBox.Show("Please select a medicine first.", "No selection",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    /// <summary>The flat shape shown in the grid (one row per medicine).</summary>
    private class MedicineRow
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Dosage { get; set; } = "";
        public string Price { get; set; } = "";
        public int Stock { get; set; }
        public string Supplier { get; set; } = "";
        public string Expiry { get; set; } = "";
        public string Prescription { get; set; } = "";
    }
}
