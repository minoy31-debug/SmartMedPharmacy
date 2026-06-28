using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The Admin screen for managing promotions (discount offers). Lists every promotion with the
/// medicine or category it targets, and supports Add / Edit / Delete via
/// <see cref="PromotionEditForm"/>.
/// </summary>
public class PromotionsForm : Form
{
    private readonly PromotionRepository _promotions = new();
    private readonly MedicineRepository _medicines = new();
    private readonly CategoryRepository _categories = new();
    private readonly DataGridView _grid = new();
    private readonly Dictionary<int, Promotion> _byId = new();

    public PromotionsForm()
    {
        BuildUi();
        Load += (_, _) => LoadPromotions();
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
        header.Controls.Add(new Label { Text = "Promotions", Font = UiTheme.TitleFont, ForeColor = UiTheme.TextDark, AutoSize = true, Location = new Point(20, 14) });

        var btnAdd = new Button { Text = "+ Add Promotion", Location = new Point(22, 60), Size = new Size(160, 40) };
        var btnEdit = new Button { Text = "Edit", Location = new Point(194, 60), Size = new Size(110, 40) };
        var btnDelete = new Button { Text = "Delete", Location = new Point(316, 60), Size = new Size(110, 40) };
        var btnRefresh = new Button { Text = "Refresh", Location = new Point(438, 60), Size = new Size(110, 40) };
        UiTheme.StylePrimaryButton(btnAdd);
        UiTheme.StyleSecondaryButton(btnEdit);
        UiTheme.StyleDangerButton(btnDelete); btnDelete.Height = 40;
        UiTheme.StyleSecondaryButton(btnRefresh);
        btnAdd.Click += (_, _) => AddPromotion();
        btnEdit.Click += (_, _) => EditSelected();
        btnDelete.Click += (_, _) => DeleteSelected();
        btnRefresh.Click += (_, _) => LoadPromotions();
        header.Controls.Add(btnAdd); header.Controls.Add(btnEdit); header.Controls.Add(btnDelete); header.Controls.Add(btnRefresh);
        Controls.Add(header);
    }

    private void LoadPromotions()
    {
        try
        {
            var medicines = _medicines.GetAll().ToDictionary(m => m.Id, m => m.Name);
            var categories = _categories.GetAll().ToDictionary(c => c.Id, c => c.Name);

            var promos = _promotions.GetAll();
            _byId.Clear();
            foreach (var p in promos) _byId[p.Id] = p;

            var rows = promos.Select(p => new PromoRow
            {
                Id = p.Id,
                Target = p.MedicineId.HasValue
                    ? "Medicine: " + (medicines.GetValueOrDefault(p.MedicineId.Value) ?? "?")
                    : p.CategoryId.HasValue
                        ? "Category: " + (categories.GetValueOrDefault(p.CategoryId.Value) ?? "?")
                        : "—",
                Discount = $"{p.DiscountPercent:0}%",
                Start = p.StartDate.ToString("yyyy-MM-dd"),
                End = p.EndDate.ToString("yyyy-MM-dd"),
                Active = p.IsActive ? "Yes" : "No",
                ValidNow = p.IsValidNow() ? "Live" : "—"
            }).ToList();

            _grid.DataSource = rows;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            if (_grid.Columns["Id"] is { } id) id.Visible = false;
            SetCol("Target", "Target", 260);
            SetCol("Discount", "Discount", 100);
            SetCol("Start", "Start", 120);
            SetCol("End", "End", 120);
            SetCol("Active", "Active", 80);
            SetCol("ValidNow", "Status", 90);
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetCol(string name, string header, int width)
    {
        if (_grid.Columns[name] is { } c) { c.HeaderText = header; c.Width = width; c.SortMode = DataGridViewColumnSortMode.NotSortable; }
    }

    private void AddPromotion()
    {
        using var dialog = new PromotionEditForm();
        if (dialog.ShowDialog() == DialogResult.OK) LoadPromotions();
    }

    private void EditSelected()
    {
        if (!TryGetSelected(out var promo)) return;
        using var dialog = new PromotionEditForm(promo);
        if (dialog.ShowDialog() == DialogResult.OK) LoadPromotions();
    }

    private void DeleteSelected()
    {
        if (!TryGetSelected(out var promo)) return;
        if (MessageBox.Show("Delete this promotion?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;
        try { _promotions.Delete(promo.Id); LoadPromotions(); }
        catch (DataAccessException ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private bool TryGetSelected(out Promotion promo)
    {
        promo = null!;
        if (_grid.CurrentRow?.DataBoundItem is PromoRow dto && _byId.TryGetValue(dto.Id, out var p))
        {
            promo = p;
            return true;
        }
        MessageBox.Show("Please select a promotion first.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    private class PromoRow
    {
        public int Id { get; set; }
        public string Target { get; set; } = "";
        public string Discount { get; set; } = "";
        public string Start { get; set; } = "";
        public string End { get; set; } = "";
        public string Active { get; set; } = "";
        public string ValidNow { get; set; } = "";
    }
}
