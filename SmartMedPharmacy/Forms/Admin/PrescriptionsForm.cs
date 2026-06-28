using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The Admin screen for verifying prescription uploads. It lists every prescription a customer
/// has attached to an order and lets the admin Approve or Reject it. An order cannot be marked
/// "Ready for pickup" until its prescription is approved (enforced in Manage Orders).
/// </summary>
public class PrescriptionsForm : Form
{
    private readonly PrescriptionRepository _prescriptions = new();
    private readonly UserRepository _users = new();
    private readonly Person _admin;

    private readonly DataGridView _grid = new();
    private readonly Dictionary<int, Prescription> _byId = new();

    public PrescriptionsForm(Person admin)
    {
        _admin = admin;
        BuildUi();
        Load += (_, _) => LoadPrescriptions();
    }

    private void BuildUi()
    {
        BackColor = UiTheme.Background;

        _grid.Dock = DockStyle.Fill;
        UiTheme.StyleGrid(_grid);
        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 0, 20, 20), BackColor = UiTheme.Background };
        gridHost.Controls.Add(_grid);
        Controls.Add(gridHost);

        var header = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = UiTheme.Background, Padding = new Padding(20, 16, 20, 0) };
        header.Controls.Add(new Label { Text = "Prescription Verification", Font = UiTheme.TitleFont, ForeColor = UiTheme.TextDark, AutoSize = true, Location = new Point(20, 14) });

        var btnView = new Button { Text = "View File", Location = new Point(22, 60), Size = new Size(120, 40) };
        var btnApprove = new Button { Text = "Approve", Location = new Point(154, 60), Size = new Size(120, 40) };
        var btnReject = new Button { Text = "Reject", Location = new Point(286, 60), Size = new Size(120, 40) };
        var btnRefresh = new Button { Text = "Refresh", Location = new Point(418, 60), Size = new Size(110, 40) };
        UiTheme.StyleSecondaryButton(btnView);
        UiTheme.StylePrimaryButton(btnApprove);
        UiTheme.StyleDangerButton(btnReject); btnReject.Height = 40;
        UiTheme.StyleSecondaryButton(btnRefresh);
        btnView.Click += (_, _) => ViewFile();
        btnApprove.Click += (_, _) => SetStatus(PrescriptionStatus.Approved);
        btnReject.Click += (_, _) => SetStatus(PrescriptionStatus.Rejected);
        btnRefresh.Click += (_, _) => LoadPrescriptions();
        _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) ViewFile(); };
        header.Controls.Add(btnView); header.Controls.Add(btnApprove); header.Controls.Add(btnReject); header.Controls.Add(btnRefresh);
        Controls.Add(header);
    }

    private void LoadPrescriptions()
    {
        try
        {
            var customers = _users.GetAll().ToDictionary(u => u.Id, u => u.FullName);

            var list = _prescriptions.GetAll();
            _byId.Clear();
            foreach (var p in list) _byId[p.Id] = p;

            var rows = list.Select(p => new PrescriptionRow
            {
                Id = p.Id,
                Customer = customers.GetValueOrDefault(p.CustomerId) ?? "?",
                File = SafeFileName(p.FilePath),
                Uploaded = p.UploadedDate.ToString("yyyy-MM-dd HH:mm"),
                Status = p.Status.ToString()
            }).ToList();

            _grid.DataSource = rows;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            if (_grid.Columns["Id"] is { } id) id.Visible = false;
            SetCol("Customer", "Customer", 200);
            SetCol("File", "File", 260);
            SetCol("Uploaded", "Uploaded", 170);
            SetCol("Status", "Status", 120);

            // Colour pending rows so they stand out as needing attention.
            foreach (DataGridViewRow row in _grid.Rows)
                if (row.DataBoundItem is PrescriptionRow dto && dto.Status == "Pending")
                    row.DefaultCellStyle.BackColor = UiTheme.Warning;
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetCol(string name, string header, int width)
    {
        if (_grid.Columns[name] is { } c) { c.HeaderText = header; c.Width = width; c.SortMode = DataGridViewColumnSortMode.NotSortable; }
    }

    /// <summary>Opens the selected prescription's uploaded file with the operating system's default app.</summary>
    private void ViewFile()
    {
        if (_grid.CurrentRow?.DataBoundItem is not PrescriptionRow dto || !_byId.TryGetValue(dto.Id, out var prescription))
        {
            MessageBox.Show("Please select a prescription first.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (string.IsNullOrWhiteSpace(prescription.FilePath) || !File.Exists(prescription.FilePath))
        {
            MessageBox.Show("The prescription file could not be found on disk.", "File missing",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            // UseShellExecute=true lets Windows open the file in its default viewer (PDF/image).
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(prescription.FilePath)
            {
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not open the file.\n\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetStatus(PrescriptionStatus status)
    {
        if (_grid.CurrentRow?.DataBoundItem is not PrescriptionRow dto || !_byId.TryGetValue(dto.Id, out var prescription))
        {
            MessageBox.Show("Please select a prescription first.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (status == PrescriptionStatus.Approved) prescription.Approve(_admin.Id);
            else prescription.Reject(_admin.Id);
            _prescriptions.Update(prescription);
            LoadPrescriptions();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Returns just the file name from a path, guarding against bad paths.</summary>
    private static string SafeFileName(string path)
    {
        try { return Path.GetFileName(path); }
        catch { return path; }
    }

    private class PrescriptionRow
    {
        public int Id { get; set; }
        public string Customer { get; set; } = "";
        public string File { get; set; } = "";
        public string Uploaded { get; set; } = "";
        public string Status { get; set; } = "";
    }
}
