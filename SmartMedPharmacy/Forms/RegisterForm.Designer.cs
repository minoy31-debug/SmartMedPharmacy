using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;

namespace SmartMedPharmacy.Forms;

partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.pnlHeader = new Panel();
        this.lblTitle = new Label();
        this.lblFullName = new Label();
        this.txtFullName = new TextBox();
        this.lblEmail = new Label();
        this.txtEmail = new TextBox();
        this.lblPhone = new Label();
        this.txtPhone = new TextBox();
        this.lblAddress = new Label();
        this.txtAddress = new TextBox();
        this.lblPassword = new Label();
        this.txtPassword = new TextBox();
        this.lblConfirm = new Label();
        this.txtConfirm = new TextBox();
        this.lblError = new Label();
        this.btnRegister = new Button();
        this.btnCancel = new Button();
        this.SuspendLayout();
        //
        // pnlHeader
        //
        this.pnlHeader.BackColor = UiTheme.Primary;
        this.pnlHeader.Dock = DockStyle.Top;
        this.pnlHeader.Height = 70;
        this.pnlHeader.Controls.Add(this.lblTitle);
        //
        // lblTitle
        //
        this.lblTitle.AutoSize = true;
        this.lblTitle.ForeColor = UiTheme.TextLight;
        this.lblTitle.Font = UiTheme.HeadingFont;
        this.lblTitle.Location = new Point(30, 20);
        this.lblTitle.Text = "Create Customer Account";
        //
        // Field labels + textboxes
        //
        ConfigureLabel(this.lblFullName, "Full name *", 100);
        ConfigureTextBox(this.txtFullName, 125);
        ConfigureLabel(this.lblEmail, "Email *", 170);
        ConfigureTextBox(this.txtEmail, 195);
        ConfigureLabel(this.lblPhone, "Phone *", 240);
        ConfigureTextBox(this.txtPhone, 265);
        ConfigureLabel(this.lblAddress, "Address", 310);
        ConfigureTextBox(this.txtAddress, 335);
        ConfigureLabel(this.lblPassword, "Password *", 380);
        ConfigureTextBox(this.txtPassword, 405);
        this.txtPassword.UseSystemPasswordChar = true;
        ConfigureLabel(this.lblConfirm, "Confirm password *", 450);
        ConfigureTextBox(this.txtConfirm, 475);
        this.txtConfirm.UseSystemPasswordChar = true;
        //
        // lblError
        //
        this.lblError.AutoSize = false;
        this.lblError.ForeColor = UiTheme.Danger;
        this.lblError.Font = UiTheme.BodyFont;
        this.lblError.Location = new Point(30, 515);
        this.lblError.Size = new Size(420, 40);
        //
        // btnRegister
        //
        this.btnRegister.Location = new Point(30, 560);
        this.btnRegister.Size = new Size(260, 44);
        this.btnRegister.Text = "Create Account";
        this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
        //
        // btnCancel
        //
        this.btnCancel.Location = new Point(300, 560);
        this.btnCancel.Size = new Size(150, 44);
        this.btnCancel.Text = "Cancel";
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        //
        // RegisterForm
        //
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = UiTheme.Surface;
        this.ClientSize = new Size(480, 630);
        this.Controls.Add(this.lblFullName);
        this.Controls.Add(this.txtFullName);
        this.Controls.Add(this.lblEmail);
        this.Controls.Add(this.txtEmail);
        this.Controls.Add(this.lblPhone);
        this.Controls.Add(this.txtPhone);
        this.Controls.Add(this.lblAddress);
        this.Controls.Add(this.txtAddress);
        this.Controls.Add(this.lblPassword);
        this.Controls.Add(this.txtPassword);
        this.Controls.Add(this.lblConfirm);
        this.Controls.Add(this.txtConfirm);
        this.Controls.Add(this.lblError);
        this.Controls.Add(this.btnRegister);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Register";
        this.AcceptButton = this.btnRegister;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    // Helper used above to keep the repetitive label setup in one place.
    private void ConfigureLabel(Label label, string text, int y)
    {
        label.AutoSize = true;
        label.Font = UiTheme.BodyFont;
        label.Location = new Point(30, y);
        label.Text = text;
    }

    // Helper used above to keep the repetitive textbox setup in one place.
    private void ConfigureTextBox(TextBox box, int y)
    {
        box.Font = new Font("Segoe UI", 11F);
        box.Location = new Point(30, y);
        box.Size = new Size(420, 27);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblFullName;
    private TextBox txtFullName;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblPhone;
    private TextBox txtPhone;
    private Label lblAddress;
    private TextBox txtAddress;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblConfirm;
    private TextBox txtConfirm;
    private Label lblError;
    private Button btnRegister;
    private Button btnCancel;
}
