using SmartMedPharmacy.Common;
using SmartMedPharmacy.Services;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// Lets a brand-new customer create an account. It validates every field with specific,
/// friendly messages, makes sure the email is not already taken, then asks the
/// <see cref="AuthService"/> to save the customer (hashing the password). Admin accounts are
/// NOT created here — only a Super Admin can create those (Phase 5).
/// </summary>
public partial class RegisterForm : Form
{
    private readonly AuthService _auth = new();

    /// <summary>The email of the account that was just created (read by LoginForm to pre-fill).</summary>
    public string RegisteredEmail { get; private set; } = string.Empty;

    public RegisterForm()
    {
        InitializeComponent();
        UiTheme.StylePrimaryButton(btnRegister);
        UiTheme.StyleSecondaryButton(btnCancel);
    }

    private void btnRegister_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";

        string fullName = txtFullName.Text.Trim();
        string email = txtEmail.Text.Trim();
        string phone = txtPhone.Text.Trim();
        string address = txtAddress.Text.Trim();
        string password = txtPassword.Text;
        string confirm = txtConfirm.Text;

        // --- Field-by-field validation, each with its own clear message ---
        if (Validation.IsBlank(fullName))
        {
            ShowError("Please enter your full name.", txtFullName);
            return;
        }
        if (!Validation.IsValidEmail(email))
        {
            ShowError("Please enter a valid email address (e.g. name@example.com).", txtEmail);
            return;
        }
        if (!Validation.IsValidPhone(phone))
        {
            ShowError("Please enter a valid phone number (7–15 digits).", txtPhone);
            return;
        }

        string? passwordProblem = Validation.ValidatePassword(password);
        if (passwordProblem is not null)
        {
            ShowError(passwordProblem, txtPassword);
            return;
        }
        if (password != confirm)
        {
            ShowError("The two passwords do not match.", txtConfirm);
            return;
        }

        try
        {
            if (_auth.IsEmailRegistered(email))
            {
                ShowError("An account with this email already exists. Please sign in instead.", txtEmail);
                return;
            }

            _auth.RegisterCustomer(fullName, email, phone, address, password);
            RegisteredEmail = email;

            MessageBox.Show("Your account has been created successfully. You can now sign in.",
                "Registration complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Registration error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    /// <summary>Shows a validation message and puts the cursor on the offending field.</summary>
    private void ShowError(string message, Control focus)
    {
        lblError.Text = message;
        focus.Focus();
    }
}
