using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The customer's own profile screen. They can edit their name, phone and address (email is
/// locked because it is the login identity). Changing the password is a separate, deliberate
/// action via <see cref="ChangePasswordForm"/>, which requires the current password first.
/// </summary>
public class CustomerProfileForm : Form
{
    private readonly UserRepository _users = new();
    private readonly Customer _customer;

    private readonly TextBox _txtFullName = new();
    private readonly TextBox _txtEmail = new();
    private readonly TextBox _txtPhone = new();
    private readonly TextBox _txtAddress = new();
    private readonly Label _lblMessage = new();

    public CustomerProfileForm(Customer customer)
    {
        _customer = customer;
        BuildUi();
        Fill();
    }

    private void BuildUi()
    {
        BackColor = UiTheme.Background;

        Controls.Add(new Label
        {
            Text = "My Profile",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(40, 30)
        });

        // White card holding the editable fields.
        var card = new Panel
        {
            Location = new Point(40, 90),
            Size = new Size(560, 420),
            BackColor = UiTheme.Surface,
            BorderStyle = BorderStyle.FixedSingle
        };

        int y = 24;
        AddField(card, "Full name *", _txtFullName, ref y);
        AddField(card, "Email (locked)", _txtEmail, ref y);
        _txtEmail.ReadOnly = true;
        _txtEmail.BackColor = Color.FromArgb(240, 240, 240);
        AddField(card, "Phone *", _txtPhone, ref y);
        AddField(card, "Address", _txtAddress, ref y);

        _lblMessage.AutoSize = true;
        _lblMessage.Location = new Point(24, y);
        _lblMessage.MaximumSize = new Size(500, 0);
        card.Controls.Add(_lblMessage);
        y += 36;

        var btnSave = new Button { Text = "Save Changes", Location = new Point(24, y), Size = new Size(240, 42) };
        var btnPassword = new Button { Text = "Change Password", Location = new Point(280, y), Size = new Size(240, 42) };
        UiTheme.StylePrimaryButton(btnSave);
        UiTheme.StyleSecondaryButton(btnPassword);
        btnSave.Click += (_, _) => Save();
        btnPassword.Click += (_, _) => ChangePassword();
        card.Controls.Add(btnSave);
        card.Controls.Add(btnPassword);

        Controls.Add(card);
    }

    private void AddField(Panel parent, string label, TextBox box, ref int y)
    {
        parent.Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(24, y) });
        box.Location = new Point(24, y + 22);
        box.Size = new Size(500, 27);
        box.Font = new Font("Segoe UI", 11F);
        parent.Controls.Add(box);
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
        _lblMessage.Text = "";
        string fullName = _txtFullName.Text.Trim();
        string phone = _txtPhone.Text.Trim();

        if (Validation.IsBlank(fullName)) { Fail("Full name is required.", _txtFullName); return; }
        if (!Validation.IsValidPhone(phone)) { Fail("Please enter a valid phone number.", _txtPhone); return; }

        try
        {
            _customer.FullName = fullName;
            _customer.Phone = phone;
            _customer.Address = _txtAddress.Text.Trim();
            _users.Update(_customer);

            _lblMessage.ForeColor = UiTheme.PrimaryDark;
            _lblMessage.Text = "Your profile has been saved.";
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ChangePassword()
    {
        using var dialog = new ChangePasswordForm(_customer);
        dialog.ShowDialog();
    }

    private void Fail(string message, Control focus)
    {
        _lblMessage.ForeColor = UiTheme.Danger;
        _lblMessage.Text = message;
        focus.Focus();
    }
}
