using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// A small dialog for restocking a medicine. It shows the current stock, asks how many units
/// arrived, and live-previews the new total — then ADDS that amount to the medicine's stock
/// (it does not replace it). Saving goes through <see cref="MedicineRepository.IncreaseStock"/>.
/// </summary>
public class RestockForm : Form
{
    private readonly MedicineRepository _medicines = new();
    private readonly Medicine _medicine;

    private readonly NumericUpDown _numUnits = new();
    private readonly Label _lblNewTotal = new();

    public RestockForm(Medicine medicine)
    {
        _medicine = medicine;
        BuildUi();
    }

    private void BuildUi()
    {
        Text = "Restock Medicine";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = UiTheme.Surface;
        ClientSize = new Size(420, 290);
        Font = UiTheme.BodyFont;

        var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = UiTheme.Primary };
        header.Controls.Add(new Label
        {
            Text = "Restock Medicine",
            ForeColor = UiTheme.TextLight,
            Font = UiTheme.HeadingFont,
            AutoSize = true,
            Location = new Point(20, 14)
        });
        Controls.Add(header);

        Controls.Add(new Label
        {
            Text = _medicine.Name,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(24, 76)
        });
        Controls.Add(new Label
        {
            Text = $"Current stock: {_medicine.StockQuantity}",
            ForeColor = Color.Gray,
            AutoSize = true,
            Location = new Point(24, 108)
        });

        Controls.Add(new Label { Text = "Units received *", AutoSize = true, Location = new Point(24, 144) });
        _numUnits.Location = new Point(24, 168);
        _numUnits.Size = new Size(150, 30);
        _numUnits.Font = new Font("Segoe UI", 12F);
        _numUnits.Minimum = 1;
        _numUnits.Maximum = 1_000_000;
        _numUnits.Value = 1;
        _numUnits.ValueChanged += (_, _) => UpdatePreview();
        Controls.Add(_numUnits);

        _lblNewTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblNewTotal.ForeColor = UiTheme.PrimaryDark;
        _lblNewTotal.AutoSize = true;
        _lblNewTotal.Location = new Point(190, 174);
        Controls.Add(_lblNewTotal);
        UpdatePreview();

        var btnConfirm = new Button { Text = "Add to Stock", Location = new Point(24, 220), Size = new Size(230, 42) };
        var btnCancel = new Button { Text = "Cancel", Location = new Point(264, 220), Size = new Size(130, 42) };
        UiTheme.StylePrimaryButton(btnConfirm);
        UiTheme.StyleSecondaryButton(btnCancel);
        btnConfirm.Click += (_, _) => Confirm();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnConfirm);
        Controls.Add(btnCancel);
        AcceptButton = btnConfirm;
    }

    /// <summary>Shows what the new stock total will be after adding the entered units.</summary>
    private void UpdatePreview()
    {
        _lblNewTotal.Text = $"New total: {_medicine.StockQuantity + (int)_numUnits.Value}";
    }

    private void Confirm()
    {
        try
        {
            _medicines.IncreaseStock(_medicine.Id, (int)_numUnits.Value);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
