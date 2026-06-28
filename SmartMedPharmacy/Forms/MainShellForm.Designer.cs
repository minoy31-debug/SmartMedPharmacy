using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;

namespace SmartMedPharmacy.Forms;

partial class MainShellForm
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
        this.pnlSidebar = new Panel();
        this.pnlLogo = new Panel();
        this.lblLogo = new Label();
        this.pnlMenu = new FlowLayoutPanel();
        this.pnlHeader = new Panel();
        this.lblWelcome = new Label();
        this.btnLogout = new Button();
        this.pnlContent = new Panel();
        this.SuspendLayout();
        //
        // pnlSidebar (left navigation column)
        //
        this.pnlSidebar.BackColor = UiTheme.Sidebar;
        this.pnlSidebar.Dock = DockStyle.Left;
        this.pnlSidebar.Width = 230;
        this.pnlSidebar.Controls.Add(this.pnlMenu);
        this.pnlSidebar.Controls.Add(this.pnlLogo);
        //
        // pnlLogo
        //
        this.pnlLogo.BackColor = UiTheme.PrimaryDark;
        this.pnlLogo.Dock = DockStyle.Top;
        this.pnlLogo.Height = 70;
        this.pnlLogo.Controls.Add(this.lblLogo);
        //
        // lblLogo
        //
        this.lblLogo.AutoSize = true;
        this.lblLogo.ForeColor = UiTheme.TextLight;
        this.lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        this.lblLogo.Location = new Point(20, 20);
        this.lblLogo.Text = "SmartMed";
        //
        // pnlMenu (buttons added in code based on role)
        //
        this.pnlMenu.Dock = DockStyle.Fill;
        this.pnlMenu.FlowDirection = FlowDirection.TopDown;
        this.pnlMenu.WrapContents = false;
        this.pnlMenu.Padding = new Padding(0, 10, 0, 0);
        //
        // pnlHeader (top bar)
        //
        this.pnlHeader.BackColor = UiTheme.Surface;
        this.pnlHeader.Dock = DockStyle.Top;
        this.pnlHeader.Height = 64;
        this.pnlHeader.Controls.Add(this.lblWelcome);
        this.pnlHeader.Controls.Add(this.btnLogout);
        //
        // lblWelcome
        //
        this.lblWelcome.AutoSize = true;
        this.lblWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblWelcome.ForeColor = UiTheme.TextDark;
        this.lblWelcome.Location = new Point(20, 18);
        this.lblWelcome.Text = "Welcome";
        //
        // btnLogout
        //
        this.btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnLogout.Size = new Size(110, 36);
        this.btnLogout.Text = "Log Out";
        this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
        //
        // pnlContent (where each screen is shown)
        //
        this.pnlContent.BackColor = UiTheme.Background;
        this.pnlContent.Dock = DockStyle.Fill;
        this.pnlContent.Padding = new Padding(0);
        //
        // MainShellForm
        //
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1100, 680);
        this.Controls.Add(this.pnlContent);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.pnlSidebar);
        this.MinimumSize = new Size(1000, 640);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "SmartMed Pharmacy";
        this.WindowState = FormWindowState.Maximized;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private Panel pnlSidebar;
    private Panel pnlLogo;
    private Label lblLogo;
    private FlowLayoutPanel pnlMenu;
    private Panel pnlHeader;
    private Label lblWelcome;
    private Button btnLogout;
    private Panel pnlContent;
}
