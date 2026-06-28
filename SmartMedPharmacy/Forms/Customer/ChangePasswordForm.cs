using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// A modal dialog for changing the signed-in customer's password. It requires the CURRENT
/// password to be entered and verified first (so nobody can change it from an unattended
/// screen), then applies the same password rules as registration to the new password before
/// hashing and saving it.
/// </summary>
public class ChangePasswordForm : Form
{
    private readonly UserRepository _users = new();
    private readonly Person _user;

    private readonly TextBox _txtCurrent = new();
    private readonly TextBox _txtNew = new();
    private readonly TextBox _txtConfirm = new();
    private readonly Label _lblError = new();

    public ChangePasswordForm(Person user)
    {
        _user = user;
        BuildUi();
    }

    private void BuildUi()
    {
        Text = "Change Password";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = UiTheme.Surface;
        ClientSize = new Size(420, 350);
        Font = UiTheme.BodyFont;

        var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = UiTheme.Primary };
        header.Controls.Add(new Label
        {
            Text = "Change Password",
            ForeColor = UiTheme.TextLight,
            Font = UiTheme.HeadingFont,
            AutoSize = true,
            Location = new Point(20, 14)
        });
        Controls.Add(header);

        int y = 76;
        AddField("Current password *", _txtCurrent, ref y);
        AddField("New password *", _txtNew, ref y);
        AddField("Confirm new password *", _txtConfirm, ref y);
        _txtCurrent.UseSystemPasswordChar = true;
        _txtNew.UseSystemPasswordChar = true;
        _txtConfirm.UseSystemPasswordChar = true;

        _lblError.ForeColor = UiTheme.Danger;
        _lblError.Location = new Point(24, y);
        _lblError.Size = new Size(370, 36);
        Controls.Add(_lblError);
        y += 42;

        var btnSave = new Button { Text = "Update Password", Location = new Point(24, y), Size = new Size(240, 42) };
        var btnCancel = new Button { Text = "Cancel", Location = new Point(274, y), Size = new Size(120, 42) };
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
        box.Location = new Point(24, y + 20);
        box.Size = new Size(370, 27);
        box.Font = new Font("Segoe UI", 11F);
        Controls.Add(box);
        y += 58;
    }

    private void Save()
    {
        _lblError.Text = "";

        // 1. The current password must be correct.
        if (!_user.VerifyPassword(_txtCurrent.Text))
        {
            Fail("Your current password is incorrect.", _txtCurrent);
            return;
        }

        // 2. The new password must pass the same rules as registration.
        string? problem = Validation.ValidatePassword(_txtNew.Text);
        if (problem is not null) { Fail(problem, _txtNew); return; }

        if (_txtNew.Text != _txtConfirm.Text)
        {
            Fail("The new passwords do not match.", _txtConfirm);
            return;
        }

        if (_txtNew.Text == _txtCurrent.Text)
        {
            Fail("The new password must be different from the current one.", _txtNew);
            return;
        }

        try
        {
            _user.PasswordHash = PasswordHasher.Hash(_txtNew.Text);
            _users.Update(_user);

            MessageBox.Show("Your password has been changed.", "Success",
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
