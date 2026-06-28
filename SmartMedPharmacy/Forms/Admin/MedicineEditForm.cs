using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// A modal dialog for adding a new medicine or editing an existing one. It loads the category
/// and supplier lists into drop-downs, validates every field with a specific message, then
/// saves via <see cref="MedicineRepository"/>. Passing a medicine puts it in "edit" mode;
/// passing null puts it in "add" mode.
/// </summary>
public class MedicineEditForm : Form
{
    private readonly MedicineRepository _medicines = new();
    private readonly CategoryRepository _categories = new();
    private readonly SupplierRepository _suppliers = new();

    private readonly Medicine? _editing;       // null when adding a new medicine

    private readonly TextBox _txtName = new();
    private readonly ComboBox _cboCategory = new();
    private readonly TextBox _txtDosage = new();
    private readonly TextBox _txtPrice = new();
    private readonly NumericUpDown _numStock = new();
    private readonly ComboBox _cboSupplier = new();
    private readonly DateTimePicker _dtExpiry = new();
    private readonly NumericUpDown _numReorder = new();
    private readonly CheckBox _chkRx = new();
    private readonly Label _lblError = new();

    public MedicineEditForm(Medicine? medicineToEdit = null)
    {
        _editing = medicineToEdit;
        BuildUi();
        LoadDropdowns();
        if (_editing is not null)
            FillFromMedicine(_editing);
    }

    private void BuildUi()
    {
        Text = _editing is null ? "Add Medicine" : "Edit Medicine";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = UiTheme.Surface;
        ClientSize = new Size(460, 620);
        Font = UiTheme.BodyFont;

        var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = UiTheme.Primary };
        header.Controls.Add(new Label
        {
            Text = Text,
            ForeColor = UiTheme.TextLight,
            Font = UiTheme.HeadingFont,
            AutoSize = true,
            Location = new Point(20, 14)
        });
        Controls.Add(header);

        int y = 74;
        AddRow("Name *", _txtName, ref y);
        AddRow("Category *", _cboCategory, ref y);
        _cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        AddRow("Dosage", _txtDosage, ref y);
        AddRow("Price (Rs.) *", _txtPrice, ref y);
        AddRow("Stock quantity *", _numStock, ref y);
        _numStock.Minimum = 0; _numStock.Maximum = 1_000_000;
        AddRow("Supplier *", _cboSupplier, ref y);
        _cboSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
        AddRow("Expiry date *", _dtExpiry, ref y);
        _dtExpiry.Format = DateTimePickerFormat.Short;
        AddRow("Reorder level *", _numReorder, ref y);
        _numReorder.Minimum = 0; _numReorder.Maximum = 100_000; _numReorder.Value = 10;

        _chkRx.Text = "Requires prescription";
        _chkRx.AutoSize = true;
        _chkRx.Location = new Point(24, y);
        Controls.Add(_chkRx);
        y += 36;

        _lblError.ForeColor = UiTheme.Danger;
        _lblError.Location = new Point(24, y);
        _lblError.Size = new Size(410, 40);
        Controls.Add(_lblError);
        y += 46;

        var btnSave = new Button { Text = "Save", Location = new Point(24, y), Size = new Size(250, 42) };
        var btnCancel = new Button { Text = "Cancel", Location = new Point(284, y), Size = new Size(150, 42) };
        UiTheme.StylePrimaryButton(btnSave);
        UiTheme.StyleSecondaryButton(btnCancel);
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        AcceptButton = btnSave;
    }

    /// <summary>Adds a "label + control" row and advances y.</summary>
    private void AddRow(string label, Control control, ref int y)
    {
        Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(24, y) });
        control.Location = new Point(200, y - 3);
        control.Size = new Size(234, 27);
        control.Font = new Font("Segoe UI", 10.5F);
        Controls.Add(control);
        y += 40;
    }

    private void LoadDropdowns()
    {
        try
        {
            _cboCategory.DataSource = _categories.GetAll();
            _cboCategory.DisplayMember = nameof(Category.Name);
            _cboCategory.ValueMember = nameof(Category.Id);

            _cboSupplier.DataSource = _suppliers.GetAll();
            _cboSupplier.DisplayMember = nameof(Supplier.Name);
            _cboSupplier.ValueMember = nameof(Supplier.Id);
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FillFromMedicine(Medicine m)
    {
        _txtName.Text = m.Name;
        _cboCategory.SelectedValue = m.CategoryId;
        _txtDosage.Text = m.Dosage;
        _txtPrice.Text = m.Price.ToString("0.00", CultureInfo.InvariantCulture);
        _numStock.Value = Math.Min(_numStock.Maximum, m.StockQuantity);
        _cboSupplier.SelectedValue = m.SupplierId;
        if (m.ExpiryDate is { } exp && exp >= _dtExpiry.MinDate && exp <= _dtExpiry.MaxDate)
            _dtExpiry.Value = exp;
        _numReorder.Value = Math.Min(_numReorder.Maximum, m.ReorderLevel);
        _chkRx.Checked = m.RequiresPrescription;
    }

    /// <summary>Validates all inputs, then saves (add or update).</summary>
    private void Save()
    {
        _lblError.Text = "";

        string name = _txtName.Text.Trim();
        if (Validation.IsBlank(name)) { Fail("Medicine name is required.", _txtName); return; }

        if (_cboCategory.SelectedValue is null) { Fail("Please choose a category.", _cboCategory); return; }
        if (_cboSupplier.SelectedValue is null) { Fail("Please choose a supplier.", _cboSupplier); return; }

        // Price must parse as a positive number.
        if (!decimal.TryParse(_txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price)
            || price <= 0)
        {
            Fail("Price must be a positive number (e.g. 12.50).", _txtPrice);
            return;
        }

        // Stock is already constrained to a non-negative whole number by the NumericUpDown.
        // Expiry must not be in the past.
        if (_dtExpiry.Value.Date < DateTime.Now.Date)
        {
            Fail("Expiry date cannot be in the past.", _dtExpiry);
            return;
        }

        try
        {
            var medicine = _editing ?? new Medicine();
            medicine.Name = name;
            medicine.CategoryId = (int)_cboCategory.SelectedValue!;
            medicine.Dosage = _txtDosage.Text.Trim();
            medicine.Price = price;
            medicine.StockQuantity = (int)_numStock.Value;
            medicine.SupplierId = (int)_cboSupplier.SelectedValue!;
            medicine.ExpiryDate = _dtExpiry.Value.Date;
            medicine.ReorderLevel = (int)_numReorder.Value;
            medicine.RequiresPrescription = _chkRx.Checked;

            if (_editing is null)
                _medicines.Add(medicine);
            else
                _medicines.Update(medicine);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Fail(string message, Control focus)
    {
        _lblError.Text = message;
        focus.Focus();
    }
}
