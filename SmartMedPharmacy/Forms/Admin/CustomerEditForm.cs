using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// A modal dialog letting an Admin view a customer's full profile and edit their name, phone
/// and address. Email is shown but locked (it is the login identity), and the password is never
/// editable here. Saving keeps the customer's existing password hash untouched.
/// </summary>
public class CustomerEditForm : Form
{
    private readonly UserRepository _users = new();
    private readonly Customer _customer;

    private readonly TextBox _txtFullName = new();
    private readonly TextBox _txtEmail = new();
    private readonly TextBox _txtPhone = new();
    private readonly TextBox _txtAddress = new();
    private readonly Label _lblError = new();

    public CustomerEditForm(Customer customer)
    {
        _customer = customer;
        BuildUi();
        Fill();
    }

    private void BuildUi()
    {
        Text = "Customer Profile";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = UiTheme.Surface;
        ClientSize = new Size(440, 400);
        Font = UiTheme.BodyFont;

        var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = UiTheme.Primary };
        header.Controls.Add(new Label
        {
            Text = "Customer Profile",
            ForeColor = UiTheme.TextLight,
            Font = UiTheme.HeadingFont,
            AutoSize = true,
            Location = new Point(20, 14)
        });
        Controls.Add(header);

        int y = 76;
        AddField("Full name *", _txtFullName, ref y);
        AddField("Email (locked)", _txtEmail, ref y);
        _txtEmail.ReadOnly = true;
        _txtEmail.BackColor = Color.FromArgb(240, 240, 240);
        AddField("Phone *", _txtPhone, ref y);
        AddField("Address", _txtAddress, ref y);

        _lblError.ForeColor = UiTheme.Danger;
        _lblError.Location = new Point(24, y);
        _lblError.Size = new Size(390, 36);
        Controls.Add(_lblError);
        y += 44;

        var btnSave = new Button { Text = "Save Changes", Location = new Point(24, y), Size = new Size(240, 42) };
        var btnCancel = new Button { Text = "Cancel", Location = new Point(274, y), Size = new Size(140, 42) };
        UiTheme.StylePrimaryButton(btnSave);
        UiTheme.StyleSecondaryButton(btnCancel);
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        AcceptButton = btnSave;
    }

    private void AddField(string label, TextBox box, ref int y)
    {
        Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(24, y) });
        box.Location = new Point(24, y + 22);
        box.Size = new Size(390, 27);
        box.Font = new Font("Segoe UI", 11F);
        Controls.Add(box);
        y += 62;
    }

    private void Fill()
    {
        _txtFullName.Text = _customer.FullName;
        _txtEmail.Text = _customer.Email;
        _txtPhone.Text = _customer.Phone;
        _txtAddress.Text = _customer.Address;
    }

    private void Save()
    {
        _lblError.Text = "";
        string fullName = _txtFullName.Text.Trim();
        string phone = _txtPhone.Text.Trim();

        if (Validation.IsBlank(fullName)) { Fail("Full name is required.", _txtFullName); return; }
        if (!Validation.IsValidPhone(phone)) { Fail("Please enter a valid phone number.", _txtPhone); return; }

        try
        {
            // Only the editable fields change; PasswordHash/Email/Role are left as they were.
            _customer.FullName = fullName;
            _customer.Phone = phone;
            _customer.Address = _txtAddress.Text.Trim();
            _users.Update(_customer);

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
