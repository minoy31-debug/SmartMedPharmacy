using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// A modal dialog (shown by <see cref="ManageAdminsForm"/>) for creating a new Admin account.
/// Only a Super Admin reaches this screen. It validates every field, checks the email is not
/// already taken, hashes the password, and saves the new user as an <see cref="Admin"/>.
///
/// This form is built entirely in code (no separate Designer file) — its layout is simple and
/// keeping it in one file makes it easy to read in full.
/// </summary>
public class CreateAdminForm : Form
{
    private readonly UserRepository _users = new();

    private readonly TextBox _txtFullName = new();
    private readonly TextBox _txtEmail = new();
    private readonly TextBox _txtPhone = new();
    private readonly TextBox _txtEmployeeId = new();
    private readonly TextBox _txtPassword = new();
    private readonly TextBox _txtConfirm = new();
    private readonly Label _lblError = new();

    public CreateAdminForm()
    {
        BuildUi();
    }

    /// <summary>Creates and lays out all the controls on this dialog.</summary>
    private void BuildUi()
    {
        Text = "Create Admin Account";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = UiTheme.Surface;
        ClientSize = new Size(440, 560);
        Font = UiTheme.BodyFont;

        var header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = UiTheme.Primary };
        header.Controls.Add(new Label
        {
            Text = "New Admin Account",
            ForeColor = UiTheme.TextLight,
            Font = UiTheme.HeadingFont,
            AutoSize = true,
            Location = new Point(20, 16)
        });
        Controls.Add(header);

        int y = 80;
        AddField("Full name *", _txtFullName, ref y);
        AddField("Email *", _txtEmail, ref y);
        AddField("Phone *", _txtPhone, ref y);
        AddField("Employee ID *", _txtEmployeeId, ref y);
        AddField("Password *", _txtPassword, ref y);
        _txtPassword.UseSystemPasswordChar = true;
        AddField("Confirm password *", _txtConfirm, ref y);
        _txtConfirm.UseSystemPasswordChar = true;

        _lblError.ForeColor = UiTheme.Danger;
        _lblError.Location = new Point(24, y);
        _lblError.Size = new Size(390, 40);
        Controls.Add(_lblError);
        y += 48;

        var btnSave = new Button { Text = "Create Account", Location = new Point(24, y), Size = new Size(240, 42) };
        var btnCancel = new Button { Text = "Cancel", Location = new Point(274, y), Size = new Size(140, 42) };
        UiTheme.StylePrimaryButton(btnSave);
        UiTheme.StyleSecondaryButton(btnCancel);
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        AcceptButton = btnSave;
    }

    /// <summary>Adds one "label above textbox" pair and advances the y position.</summary>
    private void AddField(string label, TextBox box, ref int y)
    {
        Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(24, y) });
        box.Location = new Point(24, y + 22);
        box.Size = new Size(390, 27);
        box.Font = new Font("Segoe UI", 11F);
        Controls.Add(box);
        y += 62;
    }

    /// <summary>Validates the inputs and, if all good, saves the new Admin.</summary>
    private void Save()
    {
        _lblError.Text = "";
        string fullName = _txtFullName.Text.Trim();
        string email = _txtEmail.Text.Trim();
        string phone = _txtPhone.Text.Trim();
        string employeeId = _txtEmployeeId.Text.Trim();
        string password = _txtPassword.Text;
        string confirm = _txtConfirm.Text;

        if (Validation.IsBlank(fullName)) { Fail("Please enter the admin's full name.", _txtFullName); return; }
        if (!Validation.IsValidEmail(email)) { Fail("Please enter a valid email address.", _txtEmail); return; }
        if (!Validation.IsValidPhone(phone)) { Fail("Please enter a valid phone number (7–15 digits).", _txtPhone); return; }
        if (Validation.IsBlank(employeeId)) { Fail("Please enter an employee ID.", _txtEmployeeId); return; }

        string? pwProblem = Validation.ValidatePassword(password);
        if (pwProblem is not null) { Fail(pwProblem, _txtPassword); return; }
        if (password != confirm) { Fail("The two passwords do not match.", _txtConfirm); return; }

        try
        {
            if (_users.EmailExists(email))
            {
                Fail("An account with this email already exists.", _txtEmail);
                return;
            }

            var admin = new Admin
            {
                FullName = fullName,
                Email = email,
                Phone = phone,
                EmployeeId = employeeId,
                PasswordHash = PasswordHasher.Hash(password),
                HireDate = DateTime.Now,
                CreatedDate = DateTime.Now,
                IsActive = true
            };
            _users.Add(admin);

            MessageBox.Show("Admin account created successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
