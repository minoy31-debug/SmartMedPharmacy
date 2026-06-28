using SmartMedPharmacy.Common;
using SmartMedPharmacy.Models;
using SmartMedPharmacy.Services;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The first window the user sees. It collects an email and password, asks the
/// <see cref="AuthService"/> to verify them, and on success opens the main shell for that user.
/// It also links to the customer registration form.
///
/// This form stays alive for the whole session: when the user logs out, the shell closes and
/// we simply show this login window again.
/// </summary>
public partial class LoginForm : Form
{
    private readonly AuthService _auth = new();

    public LoginForm()
    {
        InitializeComponent();
        UiTheme.StylePrimaryButton(btnLogin);
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        string email = txtEmail.Text.Trim();
        string password = txtPassword.Text;

        // Basic presence checks before hitting the database.
        if (Validation.IsBlank(email) || Validation.IsBlank(password))
        {
            lblError.Text = "Please enter both your email and password.";
            return;
        }

        try
        {
            Person? user = _auth.Login(email, password);
            if (user is null)
            {
                lblError.Text = _auth.GetLoginError(email, password);
                txtPassword.Clear();
                return;
            }

            // Success — open the role-aware shell as a modal window and hide login behind it.
            OpenShellFor(user);
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Login error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Shows the main shell for the logged-in user, then returns here on logout.</summary>
    private void OpenShellFor(Person user)
    {
        Hide();
        using (var shell = new MainShellForm(user))
        {
            shell.ShowDialog();
        }

        // Returned from the shell => the user logged out (or closed it). Reset and show login.
        txtEmail.Clear();
        txtPassword.Clear();
        lblError.Text = "";
        Show();
        txtEmail.Focus();
    }

    private void linkRegister_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var register = new RegisterForm();
        if (register.ShowDialog() == DialogResult.OK)
        {
            // Pre-fill the email they just registered with, ready to sign in.
            txtEmail.Text = register.RegisteredEmail;
            txtPassword.Focus();
            lblError.ForeColor = UiTheme.Primary;
            lblError.Text = "Account created. You can now sign in.";
        }
    }
}
