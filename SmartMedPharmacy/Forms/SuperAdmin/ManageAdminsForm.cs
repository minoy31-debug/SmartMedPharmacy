using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The Super Admin screen for managing staff accounts. It lists every Admin and SuperAdmin and
/// lets the Super Admin create new Admins and activate/deactivate existing ones. Admin accounts
/// are never hard-deleted — they are deactivated (so historical records stay intact), and a
/// Super Admin cannot deactivate their own currently-logged-in account.
/// </summary>
public class ManageAdminsForm : Form
{
    private readonly UserRepository _users = new();
    private readonly Person _currentUser;
    private readonly DataGridView _grid = new();

    public ManageAdminsForm(Person currentUser)
    {
        _currentUser = currentUser;
        BuildUi();
        // Load the data once the form is sized, so the grid's fill-columns lay out correctly.
        Load += (_, _) => LoadAdmins();
    }

    private void BuildUi()
    {
        BackColor = UiTheme.Background;

        // Grid fills the area beneath the header (added first so the header docks above it).
        _grid.Dock = DockStyle.Fill;
        _grid.Margin = new Padding(20);
        UiTheme.StyleGrid(_grid);
        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 0, 20, 20), BackColor = UiTheme.Background };
        gridHost.Controls.Add(_grid);
        Controls.Add(gridHost);

        // Header: title + toolbar buttons.
        var header = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = UiTheme.Background, Padding = new Padding(20, 16, 20, 0) };

        var title = new Label
        {
            Text = "Manage Admin Accounts",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(20, 14)
        };

        var btnCreate = new Button { Text = "+ Create Admin", Location = new Point(22, 60), Size = new Size(160, 40) };
        var btnToggle = new Button { Text = "Activate / Deactivate", Location = new Point(194, 60), Size = new Size(200, 40) };
        var btnRefresh = new Button { Text = "Refresh", Location = new Point(406, 60), Size = new Size(110, 40) };
        UiTheme.StylePrimaryButton(btnCreate);
        UiTheme.StyleSecondaryButton(btnToggle);
        UiTheme.StyleSecondaryButton(btnRefresh);
        btnCreate.Click += (_, _) => CreateAdmin();
        btnToggle.Click += (_, _) => ToggleSelected();
        btnRefresh.Click += (_, _) => LoadAdmins();

        header.Controls.Add(title);
        header.Controls.Add(btnCreate);
        header.Controls.Add(btnToggle);
        header.Controls.Add(btnRefresh);
        Controls.Add(header);
    }

    /// <summary>Loads all staff accounts into the grid.</summary>
    private void LoadAdmins()
    {
        try
        {
            var rows = _users.GetAllStaff()
                .Select(p => new AdminRow
                {
                    Id = p.Id,
                    FullName = p.FullName,
                    Email = p.Email,
                    EmployeeId = (p as StaffMember)?.EmployeeId ?? "",
                    Role = p.GetRoleName(),
                    Status = p.IsActive ? "Active" : "Deactivated"
                })
                .ToList();

            _grid.DataSource = rows;
            if (_grid.Columns["Id"] is { } idColumn)
                idColumn.Visible = false;

            // Friendlier column headers and explicit widths so every column is always visible.
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            if (_grid.Columns["FullName"] is { } c1) { c1.HeaderText = "Full Name"; c1.Width = 240; }
            if (_grid.Columns["Email"] is { } c2) { c2.Width = 320; }
            if (_grid.Columns["EmployeeId"] is { } c3) { c3.HeaderText = "Employee ID"; c3.Width = 150; }
            if (_grid.Columns["Role"] is { } c4) { c4.Width = 140; }
            if (_grid.Columns["Status"] is { } c5) { c5.Width = 140; }
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CreateAdmin()
    {
        using var dialog = new CreateAdminForm();
        if (dialog.ShowDialog() == DialogResult.OK)
            LoadAdmins();
    }

    /// <summary>Toggles the selected account between active and deactivated, with safety checks.</summary>
    private void ToggleSelected()
    {
        if (_grid.CurrentRow?.DataBoundItem is not AdminRow selected)
        {
            MessageBox.Show("Please select an account first.", "No selection",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // Safety rule: you cannot deactivate the account you are currently signed in with.
        if (selected.Id == _currentUser.Id)
        {
            MessageBox.Show("You cannot deactivate your own account while you are logged in.",
                "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Person? user = _users.GetById(selected.Id);
            if (user is null) return;

            bool deactivating = user.IsActive;
            string verb = deactivating ? "deactivate" : "reactivate";
            var confirm = MessageBox.Show(
                $"Are you sure you want to {verb} {user.FullName}'s account?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            user.IsActive = !user.IsActive;
            _users.Update(user);
            LoadAdmins();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>A flat row shape just for display in the grid.</summary>
    private class AdminRow
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string EmployeeId { get; set; } = "";
        public string Role { get; set; } = "";
        public string Status { get; set; } = "";
    }
}
