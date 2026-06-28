using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;

namespace SmartMedPharmacy.Forms;

partial class LoginForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
        pnlBrand = new Panel();
        pictureBox1 = new PictureBox();
        lblBrandTitle = new Label();
        lblBrandSub = new Label();
        lblTagline = new Label();
        pnlForm = new Panel();
        lblHeading = new Label();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblError = new Label();
        btnLogin = new Button();
        lblRegisterPrompt = new Label();
        linkRegister = new LinkLabel();
        pnlBrand.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        pnlForm.SuspendLayout();
        SuspendLayout();
        // 
        // pnlBrand
        // 
        pnlBrand.BackColor = Color.FromArgb(0, 137, 123);
        pnlBrand.Controls.Add(pictureBox1);
        pnlBrand.Controls.Add(lblBrandTitle);
        pnlBrand.Controls.Add(lblBrandSub);
        pnlBrand.Controls.Add(lblTagline);
        pnlBrand.Dock = DockStyle.Left;
        pnlBrand.Location = new Point(0, 0);
        pnlBrand.Name = "pnlBrand";
        pnlBrand.Size = new Size(383, 507);
        pnlBrand.TabIndex = 1;
        // 
        // pictureBox1
        // 
        pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
        pictureBox1.Location = new Point(47, 115);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(282, 274);
        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureBox1.TabIndex = 3;
        pictureBox1.TabStop = false;
        // 
        // lblBrandTitle
        // 
        lblBrandTitle.AutoSize = true;
        lblBrandTitle.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
        lblBrandTitle.ForeColor = Color.White;
        lblBrandTitle.Location = new Point(40, 170);
        lblBrandTitle.Name = "lblBrandTitle";
        lblBrandTitle.Size = new Size(276, 67);
        lblBrandTitle.TabIndex = 0;
        lblBrandTitle.Text = "SmartMed";
        // 
        // lblBrandSub
        // 
        lblBrandSub.AutoSize = true;
        lblBrandSub.Font = new Font("Segoe UI", 12F);
        lblBrandSub.ForeColor = Color.White;
        lblBrandSub.Location = new Point(44, 232);
        lblBrandSub.Name = "lblBrandSub";
        lblBrandSub.Size = new Size(285, 28);
        lblBrandSub.TabIndex = 1;
        lblBrandSub.Text = "Pharmacy Management System";
        // 
        // lblTagline
        // 
        lblTagline.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
        lblTagline.ForeColor = Color.White;
        lblTagline.Location = new Point(44, 280);
        lblTagline.Name = "lblTagline";
        lblTagline.Size = new Size(260, 60);
        lblTagline.TabIndex = 2;
        lblTagline.Text = "Manage medicines, orders and customers — all in one place.";
        // 
        // pnlForm
        // 
        pnlForm.BackColor = Color.White;
        pnlForm.Controls.Add(lblHeading);
        pnlForm.Controls.Add(lblEmail);
        pnlForm.Controls.Add(txtEmail);
        pnlForm.Controls.Add(lblPassword);
        pnlForm.Controls.Add(txtPassword);
        pnlForm.Controls.Add(lblError);
        pnlForm.Controls.Add(btnLogin);
        pnlForm.Controls.Add(lblRegisterPrompt);
        pnlForm.Controls.Add(linkRegister);
        pnlForm.Dock = DockStyle.Fill;
        pnlForm.Location = new Point(383, 0);
        pnlForm.Name = "pnlForm";
        pnlForm.Size = new Size(561, 507);
        pnlForm.TabIndex = 0;
        // 
        // lblHeading
        // 
        lblHeading.AutoSize = true;
        lblHeading.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblHeading.ForeColor = Color.FromArgb(33, 33, 33);
        lblHeading.Location = new Point(60, 110);
        lblHeading.Name = "lblHeading";
        lblHeading.Size = new Size(282, 32);
        lblHeading.TabIndex = 0;
        lblHeading.Text = "Sign in to your account";
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI", 10F);
        lblEmail.Location = new Point(60, 170);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(51, 23);
        lblEmail.TabIndex = 1;
        lblEmail.Text = "Email";
        // 
        // txtEmail
        // 
        txtEmail.Font = new Font("Segoe UI", 11F);
        txtEmail.Location = new Point(60, 195);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(380, 32);
        txtEmail.TabIndex = 2;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI", 10F);
        lblPassword.Location = new Point(60, 240);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(80, 23);
        lblPassword.TabIndex = 3;
        lblPassword.Text = "Password";
        // 
        // txtPassword
        // 
        txtPassword.Font = new Font("Segoe UI", 11F);
        txtPassword.Location = new Point(60, 265);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(380, 32);
        txtPassword.TabIndex = 4;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblError
        // 
        lblError.Font = new Font("Segoe UI", 10F);
        lblError.ForeColor = Color.FromArgb(198, 40, 40);
        lblError.Location = new Point(60, 300);
        lblError.Name = "lblError";
        lblError.Size = new Size(380, 40);
        lblError.TabIndex = 5;
        // 
        // btnLogin
        // 
        btnLogin.Location = new Point(60, 345);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(380, 44);
        btnLogin.TabIndex = 6;
        btnLogin.Text = "Sign In";
        btnLogin.Click += btnLogin_Click;
        // 
        // lblRegisterPrompt
        // 
        lblRegisterPrompt.AutoSize = true;
        lblRegisterPrompt.Font = new Font("Segoe UI", 10F);
        lblRegisterPrompt.Location = new Point(60, 406);
        lblRegisterPrompt.Name = "lblRegisterPrompt";
        lblRegisterPrompt.Size = new Size(128, 23);
        lblRegisterPrompt.TabIndex = 7;
        lblRegisterPrompt.Text = "New customer?";
        // 
        // linkRegister
        // 
        linkRegister.AutoSize = true;
        linkRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        linkRegister.LinkColor = Color.FromArgb(0, 137, 123);
        linkRegister.Location = new Point(223, 406);
        linkRegister.Name = "linkRegister";
        linkRegister.Size = new Size(153, 23);
        linkRegister.TabIndex = 8;
        linkRegister.TabStop = true;
        linkRegister.Text = "Create an account";
        linkRegister.LinkClicked += linkRegister_LinkClicked;
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(944, 507);
        Controls.Add(pnlForm);
        Controls.Add(pnlBrand);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "SmartMed Pharmacy — Login";
        pnlBrand.ResumeLayout(false);
        pnlBrand.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        pnlForm.ResumeLayout(false);
        pnlForm.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlBrand;
    private Label lblBrandTitle;
    private Label lblBrandSub;
    private Label lblTagline;
    private Panel pnlForm;
    private Label lblHeading;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblError;
    private Button btnLogin;
    private Label lblRegisterPrompt;
    private LinkLabel linkRegister;
    private PictureBox pictureBox1;
}
