using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// A modal dialog for creating or editing a promotion. A promotion can target either one
/// specific medicine or a whole category, gives a percentage discount, and runs between a start
/// and end date. Saved via <see cref="PromotionRepository"/>.
/// </summary>
public class PromotionEditForm : Form
{
    private readonly PromotionRepository _promotions = new();
    private readonly MedicineRepository _medicines = new();
    private readonly CategoryRepository _categories = new();
    private readonly Promotion? _editing;

    private readonly ComboBox _cboType = new();
    private readonly ComboBox _cboMedicine = new();
    private readonly ComboBox _cboCategory = new();
    private readonly NumericUpDown _numDiscount = new();
    private readonly DateTimePicker _dtStart = new();
    private readonly DateTimePicker _dtEnd = new();
    private readonly CheckBox _chkActive = new();
    private readonly Label _lblError = new();

    public PromotionEditForm(Promotion? promotionToEdit = null)
    {
        _editing = promotionToEdit;
        BuildUi();
        LoadDropdowns();
        if (_editing is not null) Fill(_editing);
        UpdateTargetVisibility();
    }

    private void BuildUi()
    {
        Text = _editing is null ? "Add Promotion" : "Edit Promotion";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = UiTheme.Surface;
        ClientSize = new Size(460, 460);
        Font = UiTheme.BodyFont;

        var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = UiTheme.Primary };
        header.Controls.Add(new Label { Text = Text, ForeColor = UiTheme.TextLight, Font = UiTheme.HeadingFont, AutoSize = true, Location = new Point(20, 14) });
        Controls.Add(header);

        int y = 76;
        AddRow("Applies to *", _cboType, ref y);
        _cboType.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboType.Items.AddRange(new object[] { "Specific Medicine", "Whole Category" });
        _cboType.SelectedIndexChanged += (_, _) => UpdateTargetVisibility();

        AddRow("Medicine", _cboMedicine, ref y);
        _cboMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
        AddRow("Category", _cboCategory, ref y);
        _cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

        AddRow("Discount % *", _numDiscount, ref y);
        _numDiscount.Minimum = 1; _numDiscount.Maximum = 100; _numDiscount.Value = 10;

        AddRow("Start date *", _dtStart, ref y);
        _dtStart.Format = DateTimePickerFormat.Short;
        AddRow("End date *", _dtEnd, ref y);
        _dtEnd.Format = DateTimePickerFormat.Short;
        _dtEnd.Value = DateTime.Now.AddMonths(1);

        _chkActive.Text = "Active";
        _chkActive.Checked = true;
        _chkActive.AutoSize = true;
        _chkActive.Location = new Point(200, y);
        Controls.Add(_chkActive);
        y += 36;

        _lblError.ForeColor = UiTheme.Danger;
        _lblError.Location = new Point(24, y);
        _lblError.Size = new Size(410, 36);
        Controls.Add(_lblError);
        y += 42;

        var btnSave = new Button { Text = "Save", Location = new Point(24, y), Size = new Size(250, 42) };
        var btnCancel = new Button { Text = "Cancel", Location = new Point(284, y), Size = new Size(150, 42) };
        UiTheme.StylePrimaryButton(btnSave);
        UiTheme.StyleSecondaryButton(btnCancel);
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnSave); Controls.Add(btnCancel);
        AcceptButton = btnSave;

        _cboType.SelectedIndex = 0;
    }

    private void AddRow(string label, Control control, ref int y)
    {
        Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(24, y) });
        control.Location = new Point(200, y - 3);
        control.Size = new Size(234, 27);
        control.Font = new Font("Segoe UI", 10.5F);
        Controls.Add(control);
        y += 42;
    }

    private void LoadDropdowns()
    {
        try
        {
            _cboMedicine.DataSource = _medicines.GetAll();
            _cboMedicine.DisplayMember = nameof(Medicine.Name);
            _cboMedicine.ValueMember = nameof(Medicine.Id);

            _cboCategory.DataSource = _categories.GetAll();
            _cboCategory.DisplayMember = nameof(Category.Name);
            _cboCategory.ValueMember = nameof(Category.Id);
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Fill(Promotion p)
    {
        if (p.MedicineId.HasValue) { _cboType.SelectedIndex = 0; _cboMedicine.SelectedValue = p.MedicineId.Value; }
        else if (p.CategoryId.HasValue) { _cboType.SelectedIndex = 1; _cboCategory.SelectedValue = p.CategoryId.Value; }
        _numDiscount.Value = Math.Clamp((decimal)p.DiscountPercent, 1, 100);
        if (p.StartDate >= _dtStart.MinDate) _dtStart.Value = p.StartDate;
        if (p.EndDate >= _dtEnd.MinDate) _dtEnd.Value = p.EndDate;
        _chkActive.Checked = p.IsActive;
    }

    /// <summary>Shows the medicine combo or the category combo depending on the target type.</summary>
    private void UpdateTargetVisibility()
    {
        bool medicineMode = _cboType.SelectedIndex == 0;
        _cboMedicine.Enabled = medicineMode;
        _cboCategory.Enabled = !medicineMode;
    }

    private void Save()
    {
        _lblError.Text = "";

        if (_dtEnd.Value.Date < _dtStart.Value.Date)
        {
            _lblError.Text = "The end date cannot be before the start date.";
            return;
        }

        try
        {
            var promo = _editing ?? new Promotion();
            if (_cboType.SelectedIndex == 0)
            {
                if (_cboMedicine.SelectedValue is not int medId) { _lblError.Text = "Please choose a medicine."; return; }
                promo.MedicineId = medId;
                promo.CategoryId = null;
            }
            else
            {
                if (_cboCategory.SelectedValue is not int catId) { _lblError.Text = "Please choose a category."; return; }
                promo.CategoryId = catId;
                promo.MedicineId = null;
            }

            promo.DiscountPercent = (double)_numDiscount.Value;
            promo.StartDate = _dtStart.Value.Date;
            promo.EndDate = _dtEnd.Value.Date;
            promo.IsActive = _chkActive.Checked;

            if (_editing is null) _promotions.Add(promo);
            else _promotions.Update(promo);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
