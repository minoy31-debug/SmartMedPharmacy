using System.Drawing;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Models;
using SmartMedPharmacy.Services;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The main application window once a user is signed in. It shows a left-hand menu whose items
/// depend on the logged-in user's role (SuperAdmin, Admin or Customer) and hosts each feature
/// screen inside the central content panel. "Log Out" closes the shell and returns to login.
///
/// For Phase 4 the menu items open simple placeholders; later phases replace each placeholder
/// with the real screen by calling <see cref="OpenChild"/>.
/// </summary>
public partial class MainShellForm : Form
{
    /// <summary>The user who is currently signed in. Child screens read this to know who they serve.</summary>
    public Person CurrentUser { get; }

    private readonly List<Button> _menuButtons = new();
    private Form? _activeChild;

    public MainShellForm(Person currentUser)
    {
        CurrentUser = currentUser;
        InitializeComponent();

        UiTheme.StyleDangerButton(btnLogout);
        lblWelcome.Text = $"Welcome, {currentUser.FullName}   ·   {RoleDisplayName(currentUser)}";

        BuildMenuForRole();
    }

    /// <summary>Adds the correct menu items for the signed-in user's role.</summary>
    private void BuildMenuForRole()
    {
        // Customers get the shopping-oriented menu...
        if (CurrentUser is Models.Customer customer)
        {
            AddMenuItem("Search Medicines", () => OpenChild(new SearchMedicinesForm(customer)));
            AddMenuItem("Track Orders", () => OpenChild(new TrackOrdersForm(customer)));
            AddMenuItem("My Profile", () => OpenChild(new CustomerProfileForm(customer)));
            return;
        }

        // ...everyone else is staff. Admin and SuperAdmin share these core items.
        AddMenuItem("Dashboard", () => OpenChild(new DashboardForm()));
        AddMenuItem("Manage Medicines", () => OpenChild(new ManageMedicinesForm()));
        AddMenuItem("Manage Categories", () => OpenChild(new ManageCategoriesForm()));
        AddMenuItem("Manage Suppliers", () => OpenChild(new ManageSuppliersForm()));
        AddMenuItem("Manage Customers", () => OpenChild(new ManageCustomersForm()));
        AddMenuItem("Manage Orders", () => OpenChild(new ManageOrdersForm()));
        AddMenuItem("Reports", () => OpenChild(new ReportsForm()));
        AddMenuItem("Promotions", () => OpenChild(new PromotionsForm()));
        AddMenuItem("Prescriptions", () => OpenChild(new PrescriptionsForm(CurrentUser)));

        // SuperAdmin gets two extra items on top of the Admin menu.
        if (CurrentUser is Models.SuperAdmin)
        {
            AddMenuItem("Manage Admins", () => OpenChild(new ManageAdminsForm(CurrentUser)));
            AddMenuItem("System Settings", () => OpenChild(new SystemSettingsForm()));
        }
    }

    /// <summary>
    /// Selects the first menu item once the form is actually on screen. We do this here rather
    /// than in the constructor because a button can only be "clicked" after the form is shown.
    /// </summary>
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        SelectFirstMenuItem();

        // Staff (Admin / SuperAdmin) get a heads-up about medicines expiring soon, once at login.
        if (CurrentUser is Admin)
            ShowExpiryNotice();
    }

    /// <summary>Shows a one-time expiry warning to staff if any medicines are expiring soon.</summary>
    private void ShowExpiryNotice()
    {
        try
        {
            string? notice = new NotificationService().BuildExpiryNotice();
            if (notice is not null)
                MessageBox.Show(notice, "Expiry warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (DataAccessException)
        {
            // A failed notice should never stop the user from working — just skip it.
        }
    }

    /// <summary>Creates one styled sidebar button wired to the supplied action.</summary>
    private void AddMenuItem(string text, Action onClick)
    {
        var button = new Button
        {
            Text = "   " + text,
            TextAlign = ContentAlignment.MiddleLeft,
            Width = 226,
            Height = 48,
            Margin = new Padding(0),
            FlatStyle = FlatStyle.Flat,
            ForeColor = UiTheme.TextLight,
            BackColor = UiTheme.Sidebar,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
            Cursor = Cursors.Hand,
            TabStop = false
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;

        button.Click += (_, _) =>
        {
            SetActiveButton(button);
            onClick();
        };

        _menuButtons.Add(button);
        pnlMenu.Controls.Add(button);
    }

    /// <summary>Highlights the chosen menu button and un-highlights the others.</summary>
    private void SetActiveButton(Button active)
    {
        foreach (var button in _menuButtons)
            button.BackColor = button == active ? UiTheme.Primary : UiTheme.Sidebar;
    }

    private void SelectFirstMenuItem()
    {
        if (_menuButtons.Count > 0)
            _menuButtons[0].PerformClick();
    }

    /// <summary>
    /// Shows a feature screen inside the content area. Later phases call this with the real
    /// forms (e.g. ManageMedicinesForm). It embeds the form rather than opening a new window.
    /// </summary>
    public void OpenChild(Form child)
    {
        // Dispose the screen we were showing, if any.
        _activeChild?.Dispose();

        // Turn off auto-scaling on the embedded form so it fits the content panel exactly,
        // instead of re-scaling itself larger than the visible area.
        child.AutoScaleMode = AutoScaleMode.None;
        child.TopLevel = false;
        child.FormBorderStyle = FormBorderStyle.None;
        child.Dock = DockStyle.Fill;
        _activeChild = child;

        pnlContent.Controls.Clear();
        pnlContent.Controls.Add(child);
        child.Show();
    }

    /// <summary>Temporary stand-in shown until a real screen is built for a menu item.</summary>
    private void ShowPlaceholder(string title, int phase)
    {
        pnlContent.Controls.Clear();
        _activeChild?.Dispose();
        _activeChild = null;

        var heading = new Label
        {
            Text = title,
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(40, 40)
        };
        var note = new Label
        {
            Text = $"This screen is built in Phase {phase}.",
            Font = UiTheme.BodyFont,
            ForeColor = Color.Gray,
            AutoSize = true,
            Location = new Point(42, 90)
        };
        pnlContent.Controls.Add(heading);
        pnlContent.Controls.Add(note);
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        var confirm = MessageBox.Show("Are you sure you want to log out?", "Log Out",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm == DialogResult.Yes)
            Close(); // returns control to LoginForm, which shows itself again
    }

    /// <summary>Turns the role into friendly title-case text for the header.</summary>
    private static string RoleDisplayName(Person user) => user switch
    {
        Models.SuperAdmin => "Super Admin",
        Models.Admin => "Admin",
        Models.Customer => "Customer",
        _ => user.GetRoleName()
    };
}
