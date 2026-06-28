using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The Admin screen for managing customer records. Lists all customers and provides a
/// live search box (by name or email) plus the ability to view/edit a customer's profile
/// (via <see cref="CustomerEditForm"/>). Searching is done with a simple in-memory filter
/// over the already-loaded list.
/// </summary>
public class ManageCustomersForm : Form
{
    private readonly UserRepository _users = new();
    private readonly DataGridView _grid = new();
    private readonly TextBox _txtSearch = new();

    private List<Customer> _all = new();           // everything loaded from the database
    private readonly Dictionary<int, Customer> _byId = new();

    public ManageCustomersForm()
    {
        BuildUi();
        Load += (_, _) => LoadCustomers();
    }

    private void BuildUi()
    {
        BackColor = UiTheme.Background;

        _grid.Dock = DockStyle.Fill;
        UiTheme.StyleGrid(_grid);
        _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditSelected(); };
        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 0, 20, 20), BackColor = UiTheme.Background };
        gridHost.Controls.Add(_grid);
        Controls.Add(gridHost);

        var header = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = UiTheme.Background, Padding = new Padding(20, 16, 20, 0) };

        header.Controls.Add(new Label
        {
            Text = "Manage Customers",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(20, 14)
        });

        header.Controls.Add(new Label { Text = "Search (name or email):", AutoSize = true, Location = new Point(22, 70) });
        _txtSearch.Location = new Point(190, 66);
        _txtSearch.Size = new Size(280, 27);
        _txtSearch.Font = new Font("Segoe UI", 10.5F);
        _txtSearch.TextChanged += (_, _) => ApplyFilter();
        header.Controls.Add(_txtSearch);

        var btnEdit = new Button { Text = "View / Edit", Location = new Point(486, 64), Size = new Size(130, 40) };
        var btnRefresh = new Button { Text = "Refresh", Location = new Point(628, 64), Size = new Size(110, 40) };
        UiTheme.StyleSecondaryButton(btnEdit);
        UiTheme.StyleSecondaryButton(btnRefresh);
        btnEdit.Click += (_, _) => EditSelected();
        btnRefresh.Click += (_, _) => LoadCustomers();
        header.Controls.Add(btnEdit);
        header.Controls.Add(btnRefresh);

        Controls.Add(header);
    }

    private void LoadCustomers()
    {
        try
        {
            _all = _users.GetAllCustomers();
            _byId.Clear();
            foreach (var c in _all)
                _byId[c.Id] = c;
            ApplyFilter();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Filters the loaded customers by the search text (case-insensitive, matches name OR email)
    /// and rebinds the grid. An empty search shows everyone.
    /// </summary>
    private void ApplyFilter()
    {
        string term = _txtSearch.Text.Trim().ToLowerInvariant();

        IEnumerable<Customer> filtered = _all;
        if (term.Length > 0)
            filtered = _all.Where(c =>
                c.FullName.ToLowerInvariant().Contains(term) ||
                c.Email.ToLowerInvariant().Contains(term));

        var rows = filtered.Select(c => new CustomerRow
        {
            Id = c.Id,
            FullName = c.FullName,
            Email = c.Email,
            Phone = c.Phone ?? "",
            Address = c.Address ?? "",
            Registered = c.CreatedDate.ToString("yyyy-MM-dd")
        }).ToList();

        _grid.DataSource = rows;
        ConfigureColumns();
    }

    private void ConfigureColumns()
    {
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        if (_grid.Columns["Id"] is { } id) id.Visible = false;
        SetCol("FullName", "Full Name", 200);
        SetCol("Email", "Email", 240);
        SetCol("Phone", "Phone", 140);
        SetCol("Address", "Address", 240);
        SetCol("Registered", "Registered", 110);
    }

    private void SetCol(string name, string header, int width)
    {
        if (_grid.Columns[name] is { } c)
        {
            c.HeaderText = header;
            c.Width = width;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
        }
    }

    private void EditSelected()
    {
        if (_grid.CurrentRow?.DataBoundItem is not CustomerRow dto || !_byId.TryGetValue(dto.Id, out var customer))
        {
            MessageBox.Show("Please select a customer first.", "No selection",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new CustomerEditForm(customer);
        if (dialog.ShowDialog() == DialogResult.OK)
            LoadCustomers();
    }

    private class CustomerRow
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string Registered { get; set; } = "";
    }
}
