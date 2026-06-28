using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// A small modal dialog for adding or editing a medicine category. A category is just a name,
/// so the form validates that it is not empty and not a duplicate, then saves it via
/// <see cref="CategoryRepository"/>.
/// </summary>
public class CategoryEditForm : Form
{
    private readonly CategoryRepository _categories = new();
    private readonly Category? _editing;
    private readonly TextBox _txtName = new();
    private readonly Label _lblError = new();

    public CategoryEditForm(Category? categoryToEdit = null)
    {
        _editing = categoryToEdit;
        BuildUi();
        if (_editing is not null) _txtName.Text = _editing.Name;
    }

    private void BuildUi()
    {
        Text = _editing is null ? "Add Category" : "Edit Category";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = UiTheme.Surface;
        ClientSize = new Size(400, 220);
        Font = UiTheme.BodyFont;

        var header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = UiTheme.Primary };
        header.Controls.Add(new Label { Text = Text, ForeColor = UiTheme.TextLight, Font = UiTheme.HeadingFont, AutoSize = true, Location = new Point(20, 12) });
        Controls.Add(header);

        Controls.Add(new Label { Text = "Category name *", AutoSize = true, Location = new Point(24, 76) });
        _txtName.Location = new Point(24, 100);
        _txtName.Size = new Size(350, 28);
        _txtName.Font = new Font("Segoe UI", 11F);
        Controls.Add(_txtName);

        _lblError.ForeColor = UiTheme.Danger;
        _lblError.Location = new Point(24, 134);
        _lblError.Size = new Size(350, 20);
        Controls.Add(_lblError);

        var btnSave = new Button { Text = "Save", Location = new Point(24, 162), Size = new Size(230, 42) };
        var btnCancel = new Button { Text = "Cancel", Location = new Point(264, 162), Size = new Size(110, 42) };
        UiTheme.StylePrimaryButton(btnSave);
        UiTheme.StyleSecondaryButton(btnCancel);
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnSave); Controls.Add(btnCancel);
        AcceptButton = btnSave;
    }

    private void Save()
    {
        _lblError.Text = "";
        string name = _txtName.Text.Trim();
        if (Validation.IsBlank(name)) { _lblError.Text = "Please enter a category name."; _txtName.Focus(); return; }

        try
        {
            // Block duplicate names (ignoring the one being edited).
            bool duplicate = _categories.GetAll()
                .Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase) && c.Id != _editing?.Id);
            if (duplicate) { _lblError.Text = "A category with this name already exists."; _txtName.Focus(); return; }

            var category = _editing ?? new Category();
            category.Name = name;
            if (_editing is null) _categories.Add(category);
            else _categories.Update(category);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
