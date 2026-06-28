using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The Admin screen for managing suppliers. Lists every supplier with how many medicines come
/// from them, and supports Add / Edit / Delete (a supplier still used by a medicine cannot be
/// deleted).
/// </summary>
public class ManageSuppliersForm : Form
{
    private readonly SupplierRepository _suppliers = new();
    private readonly MedicineRepository _medicines = new();
    private readonly DataGridView _grid = new();
    private readonly Dictionary<int, Supplier> _byId = new();
    private Dictionary<int, int> _usage = new();

    public ManageSuppliersForm()
    {
        BuildUi();
        Load += (_, _) => LoadSuppliers();
    }

    private void BuildUi()
    {
        BackColor = UiTheme.Background;

        _grid.Dock = DockStyle.Fill;
        UiTheme.StyleGrid(_grid);
        _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditSelected(); };
        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 0, 20, 20), BackColor = UiTheme.Background };
        gridHost.Controls.Add(_grid);
        Controls.Add(gridHost);

        var header = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = UiTheme.Background, Padding = new Padding(20, 16, 20, 0) };
        header.Controls.Add(new Label { Text = "Manage Suppliers", Font = UiTheme.TitleFont, ForeColor = UiTheme.TextDark, AutoSize = true, Location = new Point(20, 14) });

        var btnAdd = new Button { Text = "+ Add Supplier", Location = new Point(22, 60), Size = new Size(160, 40) };
        var btnEdit = new Button { Text = "Edit", Location = new Point(194, 60), Size = new Size(110, 40) };
        var btnDelete = new Button { Text = "Delete", Location = new Point(316, 60), Size = new Size(110, 40) };
        var btnRefresh = new Button { Text = "Refresh", Location = new Point(438, 60), Size = new Size(110, 40) };
        UiTheme.StylePrimaryButton(btnAdd);
        UiTheme.StyleSecondaryButton(btnEdit);
        UiTheme.StyleDangerButton(btnDelete); btnDelete.Height = 40;
        UiTheme.StyleSecondaryButton(btnRefresh);
        btnAdd.Click += (_, _) => AddSupplier();
        btnEdit.Click += (_, _) => EditSelected();
        btnDelete.Click += (_, _) => DeleteSelected();
        btnRefresh.Click += (_, _) => LoadSuppliers();
        header.Controls.Add(btnAdd); header.Controls.Add(btnEdit); header.Controls.Add(btnDelete); header.Controls.Add(btnRefresh);
        Controls.Add(header);
    }

    private void LoadSuppliers()
    {
        try
        {
            _usage = _medicines.GetAll()
                .GroupBy(m => m.SupplierId)
                .ToDictionary(g => g.Key, g => g.Count());

            var suppliers = _suppliers.GetAll();
            _byId.Clear();
            foreach (var s in suppliers) _byId[s.Id] = s;

            var rows = suppliers.Select(s => new SupplierRow
            {
                Id = s.Id,
                Name = s.Name,
                ContactInfo = s.ContactInfo ?? "",
                Medicines = _usage.GetValueOrDefault(s.Id, 0)
            }).ToList();

            _grid.DataSource = rows;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            if (_grid.Columns["Id"] is { } id) id.Visible = false;
            if (_grid.Columns["Name"] is { } c1) { c1.HeaderText = "Supplier"; c1.Width = 240; c1.SortMode = DataGridViewColumnSortMode.NotSortable; }
            if (_grid.Columns["ContactInfo"] is { } c2) { c2.HeaderText = "Contact info"; c2.Width = 320; c2.SortMode = DataGridViewColumnSortMode.NotSortable; }
            if (_grid.Columns["Medicines"] is { } c3) { c3.HeaderText = "Medicines supplied"; c3.Width = 160; c3.SortMode = DataGridViewColumnSortMode.NotSortable; }
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddSupplier()
    {
        using var dialog = new SupplierEditForm();
        if (dialog.ShowDialog() == DialogResult.OK) LoadSuppliers();
    }

    private void EditSelected()
    {
        if (!TryGetSelected(out var supplier)) return;
        using var dialog = new SupplierEditForm(supplier);
        if (dialog.ShowDialog() == DialogResult.OK) LoadSuppliers();
    }

    private void DeleteSelected()
    {
        if (!TryGetSelected(out var supplier)) return;

        if (_usage.GetValueOrDefault(supplier.Id, 0) > 0)
        {
            MessageBox.Show("This supplier still supplies one or more medicines, so it cannot be deleted.\n" +
                "Re-assign those medicines to another supplier first.",
                "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Delete supplier \"{supplier.Name}\"?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try { _suppliers.Delete(supplier.Id); LoadSuppliers(); }
        catch (DataAccessException ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private bool TryGetSelected(out Supplier supplier)
    {
        supplier = null!;
        if (_grid.CurrentRow?.DataBoundItem is SupplierRow dto && _byId.TryGetValue(dto.Id, out var s))
        {
            supplier = s;
            return true;
        }
        MessageBox.Show("Please select a supplier first.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    private class SupplierRow
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string ContactInfo { get; set; } = "";
        public int Medicines { get; set; }
    }
}
