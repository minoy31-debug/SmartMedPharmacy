using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// A small modal dialog for adding or editing a supplier (its name and contact details).
/// Validates the name is not empty, then saves via <see cref="SupplierRepository"/>.
/// </summary>
public class SupplierEditForm : Form
{
    private readonly SupplierRepository _suppliers = new();
    private readonly Supplier? _editing;
    private readonly TextBox _txtName = new();
    private readonly TextBox _txtContact = new();
    private readonly Label _lblError = new();

    public SupplierEditForm(Supplier? supplierToEdit = null)
    {
        _editing = supplierToEdit;
        BuildUi();
        if (_editing is not null) { _txtName.Text = _editing.Name; _txtContact.Text = _editing.ContactInfo; }
    }

    private void BuildUi()
    {
        Text = _editing is null ? "Add Supplier" : "Edit Supplier";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = UiTheme.Surface;
        ClientSize = new Size(420, 300);
        Font = UiTheme.BodyFont;

        var header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = UiTheme.Primary };
        header.Controls.Add(new Label { Text = Text, ForeColor = UiTheme.TextLight, Font = UiTheme.HeadingFont, AutoSize = true, Location = new Point(20, 12) });
        Controls.Add(header);

        Controls.Add(new Label { Text = "Supplier name *", AutoSize = true, Location = new Point(24, 76) });
        _txtName.Location = new Point(24, 100); _txtName.Size = new Size(370, 28); _txtName.Font = new Font("Segoe UI", 11F);
        Controls.Add(_txtName);

        Controls.Add(new Label { Text = "Contact info (phone / email)", AutoSize = true, Location = new Point(24, 140) });
        _txtContact.Location = new Point(24, 164); _txtContact.Size = new Size(370, 28); _txtContact.Font = new Font("Segoe UI", 11F);
        Controls.Add(_txtContact);

        _lblError.ForeColor = UiTheme.Danger;
        _lblError.Location = new Point(24, 200);
        _lblError.Size = new Size(370, 20);
        Controls.Add(_lblError);

        var btnSave = new Button { Text = "Save", Location = new Point(24, 234), Size = new Size(250, 42) };
        var btnCancel = new Button { Text = "Cancel", Location = new Point(284, 234), Size = new Size(110, 42) };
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
        if (Validation.IsBlank(name)) { _lblError.Text = "Please enter a supplier name."; _txtName.Focus(); return; }

        try
        {
            var supplier = _editing ?? new Supplier();
            supplier.Name = name;
            supplier.ContactInfo = _txtContact.Text.Trim();
            if (_editing is null) _suppliers.Add(supplier);
            else _suppliers.Update(supplier);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
