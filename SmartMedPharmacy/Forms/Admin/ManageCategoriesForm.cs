using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The Admin screen for managing medicine categories. Lists every category with how many
/// medicines use it, and supports Add / Edit / Delete (a category that is still used by a
/// medicine cannot be deleted).
/// </summary>
public class ManageCategoriesForm : Form
{
    private readonly CategoryRepository _categories = new();
    private readonly MedicineRepository _medicines = new();
    private readonly DataGridView _grid = new();
    private readonly Dictionary<int, Category> _byId = new();
    private Dictionary<int, int> _usage = new();

    public ManageCategoriesForm()
    {
        BuildUi();
        Load += (_, _) => LoadCategories();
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
        header.Controls.Add(new Label { Text = "Manage Categories", Font = UiTheme.TitleFont, ForeColor = UiTheme.TextDark, AutoSize = true, Location = new Point(20, 14) });

        var btnAdd = new Button { Text = "+ Add Category", Location = new Point(22, 60), Size = new Size(160, 40) };
        var btnEdit = new Button { Text = "Edit", Location = new Point(194, 60), Size = new Size(110, 40) };
        var btnDelete = new Button { Text = "Delete", Location = new Point(316, 60), Size = new Size(110, 40) };
        var btnRefresh = new Button { Text = "Refresh", Location = new Point(438, 60), Size = new Size(110, 40) };
        UiTheme.StylePrimaryButton(btnAdd);
        UiTheme.StyleSecondaryButton(btnEdit);
        UiTheme.StyleDangerButton(btnDelete); btnDelete.Height = 40;
        UiTheme.StyleSecondaryButton(btnRefresh);
        btnAdd.Click += (_, _) => AddCategory();
        btnEdit.Click += (_, _) => EditSelected();
        btnDelete.Click += (_, _) => DeleteSelected();
        btnRefresh.Click += (_, _) => LoadCategories();
        header.Controls.Add(btnAdd); header.Controls.Add(btnEdit); header.Controls.Add(btnDelete); header.Controls.Add(btnRefresh);
        Controls.Add(header);
    }

    private void LoadCategories()
    {
        try
        {
            // Count how many medicines use each category.
            _usage = _medicines.GetAll()
                .GroupBy(m => m.CategoryId)
                .ToDictionary(g => g.Key, g => g.Count());

            var categories = _categories.GetAll();
            _byId.Clear();
            foreach (var c in categories) _byId[c.Id] = c;

            var rows = categories.Select(c => new CategoryRow
            {
                Id = c.Id,
                Name = c.Name,
                Medicines = _usage.GetValueOrDefault(c.Id, 0)
            }).ToList();

            _grid.DataSource = rows;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            if (_grid.Columns["Id"] is { } id) id.Visible = false;
            if (_grid.Columns["Name"] is { } c1) { c1.HeaderText = "Category"; c1.Width = 280; c1.SortMode = DataGridViewColumnSortMode.NotSortable; }
            if (_grid.Columns["Medicines"] is { } c2) { c2.HeaderText = "Medicines using it"; c2.Width = 160; c2.SortMode = DataGridViewColumnSortMode.NotSortable; }
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddCategory()
    {
        using var dialog = new CategoryEditForm();
        if (dialog.ShowDialog() == DialogResult.OK) LoadCategories();
    }

    private void EditSelected()
    {
        if (!TryGetSelected(out var category)) return;
        using var dialog = new CategoryEditForm(category);
        if (dialog.ShowDialog() == DialogResult.OK) LoadCategories();
    }

    private void DeleteSelected()
    {
        if (!TryGetSelected(out var category)) return;

        // Guard: do not delete a category that medicines still reference.
        if (_usage.GetValueOrDefault(category.Id, 0) > 0)
        {
            MessageBox.Show("This category is still used by one or more medicines, so it cannot be deleted.\n" +
                "Re-assign those medicines to another category first.",
                "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Delete category \"{category.Name}\"?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        try { _categories.Delete(category.Id); LoadCategories(); }
        catch (DataAccessException ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private bool TryGetSelected(out Category category)
    {
        category = null!;
        if (_grid.CurrentRow?.DataBoundItem is CategoryRow dto && _byId.TryGetValue(dto.Id, out var c))
        {
            category = c;
            return true;
        }
        MessageBox.Show("Please select a category first.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    private class CategoryRow
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Medicines { get; set; }
    }
}
