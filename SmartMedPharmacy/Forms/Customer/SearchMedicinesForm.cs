using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;
using SmartMedPharmacy.Services;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The customer's "shop" screen: search/filter the medicines, add them to a cart, and place an
/// order. Searching uses <see cref="MedicineSearchService"/> (linear search for the live filter
/// and price range, binary search for an exact-name lookup). Out-of-stock medicines are not
/// shown as orderable. Placing the order saves it, decrements stock, and (if any item needs a
/// prescription) asks the customer to attach a prescription file first.
/// </summary>
public class SearchMedicinesForm : Form
{
    private readonly Customer _customer;
    private readonly MedicineRepository _medicines = new();
    private readonly CategoryRepository _categories = new();
    private readonly OrderRepository _orders = new();
    private readonly PrescriptionRepository _prescriptions = new();
    private readonly CartService _cart = new();

    private List<Medicine> _inStock = new();
    private MedicineSearchService _search = new(Enumerable.Empty<Medicine>());
    private PromotionService _promos = new();

    // Filter controls
    private readonly TextBox _txtSearch = new();
    private readonly ComboBox _cboCategory = new();
    private readonly TextBox _txtMin = new();
    private readonly TextBox _txtMax = new();
    private readonly NumericUpDown _numQty = new();

    // Grids
    private readonly DataGridView _results = new();
    private readonly DataGridView _cartGrid = new();
    private readonly Label _lblTotal = new();

    public SearchMedicinesForm(Customer customer)
    {
        _customer = customer;
        BuildUi();
        Load += (_, _) => LoadData();
    }

    // ---------------- UI ----------------

    private void BuildUi()
    {
        BackColor = UiTheme.Background;

        BuildResultsArea();   // fills the centre
        BuildCartPanel();     // docks right
        BuildHeader();        // docks top (added last so it spans the full width)
    }

    private void BuildResultsArea()
    {
        _results.Dock = DockStyle.Fill;
        UiTheme.StyleGrid(_results);
        _results.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) AddSelectedToCart(); };

        // Bottom bar: quantity + Add to Cart.
        var bar = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = UiTheme.Background };
        bar.Controls.Add(new Label { Text = "Qty:", AutoSize = true, Location = new Point(4, 18) });
        _numQty.Location = new Point(44, 14);
        _numQty.Size = new Size(70, 27);
        _numQty.Minimum = 1; _numQty.Maximum = 100000; _numQty.Value = 1;
        bar.Controls.Add(_numQty);
        var btnAdd = new Button { Text = "Add to Cart", Location = new Point(128, 12), Size = new Size(150, 38) };
        UiTheme.StylePrimaryButton(btnAdd);
        btnAdd.Click += (_, _) => AddSelectedToCart();
        bar.Controls.Add(btnAdd);

        var host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 0, 10, 20), BackColor = UiTheme.Background };
        host.Controls.Add(_results);
        host.Controls.Add(bar);
        Controls.Add(host);
    }

    private void BuildCartPanel()
    {
        var panel = new Panel { Dock = DockStyle.Right, Width = 470, BackColor = UiTheme.Background, Padding = new Padding(10, 0, 20, 20) };

        var title = new Label
        {
            Text = "Your Cart",
            Dock = DockStyle.Top,
            Height = 36,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.TextDark
        };

        _cartGrid.Dock = DockStyle.Fill;
        UiTheme.StyleGrid(_cartGrid);
        _cartGrid.ReadOnly = false;               // the quantity column is editable
        _cartGrid.CellValidating += CartGrid_CellValidating;
        _cartGrid.CellEndEdit += CartGrid_CellEndEdit;

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 110, BackColor = UiTheme.Background };
        _lblTotal.Text = "Total: Rs. 0.00";
        _lblTotal.Font = UiTheme.HeadingFont;
        _lblTotal.ForeColor = UiTheme.TextDark;
        _lblTotal.AutoSize = true;
        _lblTotal.Location = new Point(2, 6);
        var btnRemove = new Button { Text = "Remove", Location = new Point(2, 44), Size = new Size(140, 40) };
        var btnPlace = new Button { Text = "Place Order", Location = new Point(150, 44), Size = new Size(280, 40) };
        UiTheme.StyleSecondaryButton(btnRemove);
        UiTheme.StylePrimaryButton(btnPlace);
        btnRemove.Click += (_, _) => RemoveSelectedFromCart();
        btnPlace.Click += (_, _) => PlaceOrder();
        bottom.Controls.Add(_lblTotal);
        bottom.Controls.Add(btnRemove);
        bottom.Controls.Add(btnPlace);

        panel.Controls.Add(_cartGrid);
        panel.Controls.Add(bottom);
        panel.Controls.Add(title);
        Controls.Add(panel);
    }

    private void BuildHeader()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = UiTheme.Background, Padding = new Padding(20, 16, 20, 0) };

        header.Controls.Add(new Label
        {
            Text = "Search Medicines",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(20, 14)
        });

        header.Controls.Add(new Label { Text = "Search:", AutoSize = true, Location = new Point(22, 72) });
        _txtSearch.Location = new Point(80, 68);
        _txtSearch.Size = new Size(220, 27);
        _txtSearch.TextChanged += (_, _) => ApplyFilters();   // live linear-search filter
        header.Controls.Add(_txtSearch);

        header.Controls.Add(new Label { Text = "Category:", AutoSize = true, Location = new Point(316, 72) });
        _cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboCategory.Location = new Point(386, 68);
        _cboCategory.Size = new Size(160, 27);
        _cboCategory.SelectedIndexChanged += (_, _) => ApplyFilters();
        header.Controls.Add(_cboCategory);

        header.Controls.Add(new Label { Text = "Price:", AutoSize = true, Location = new Point(562, 72) });
        _txtMin.Location = new Point(606, 68); _txtMin.Size = new Size(70, 27);
        _txtMin.PlaceholderText = "min";
        _txtMin.TextChanged += (_, _) => ApplyFilters();
        header.Controls.Add(_txtMin);
        header.Controls.Add(new Label { Text = "to", AutoSize = true, Location = new Point(682, 72) });
        _txtMax.Location = new Point(706, 68); _txtMax.Size = new Size(70, 27);
        _txtMax.PlaceholderText = "max";
        _txtMax.TextChanged += (_, _) => ApplyFilters();
        header.Controls.Add(_txtMax);

        var btnExact = new Button { Text = "Exact name lookup (binary)", Location = new Point(796, 64), Size = new Size(230, 36) };
        UiTheme.StyleSecondaryButton(btnExact);
        btnExact.Click += (_, _) => ExactLookup();
        header.Controls.Add(btnExact);

        Controls.Add(header);
    }

    // ---------------- data + filtering ----------------

    private void LoadData()
    {
        try
        {
            // Only medicines actually in stock are orderable.
            _inStock = _medicines.GetAll().Where(m => m.StockQuantity > 0).ToList();
            _search = new MedicineSearchService(_inStock);
            _promos = new PromotionService();   // refresh active promotions

            _cboCategory.Items.Clear();
            _cboCategory.Items.Add("All Categories");
            foreach (var category in _categories.GetAll())
                _cboCategory.Items.Add(category.Name);
            _cboCategory.SelectedIndex = 0;

            ApplyFilters();
            RefreshCart();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Combines the three filters: linear search on the text, then the price-range linear scan,
    /// then a category match. All run over the in-stock list.
    /// </summary>
    private void ApplyFilters()
    {
        // 1. Text filter (linear search over name/category).
        List<Medicine> list = _search.LinearSearch(_txtSearch.Text);

        // 2. Price range (a second linear scan via the search service).
        decimal min = ParsePrice(_txtMin.Text, 0m);
        decimal max = ParsePrice(_txtMax.Text, decimal.MaxValue);
        list = new MedicineSearchService(list).FilterByPriceRange(min, max);

        // 3. Category (a simple exact match on the chosen category).
        if (_cboCategory.SelectedIndex > 0 && _cboCategory.SelectedItem is string cat)
            list = list.Where(m => string.Equals(m.CategoryName, cat, StringComparison.OrdinalIgnoreCase)).ToList();

        BindResults(list);
    }

    /// <summary>Runs the binary search for an exact medicine name and shows just that result.</summary>
    private void ExactLookup()
    {
        string target = _txtSearch.Text.Trim();
        if (Validation.IsBlank(target))
        {
            MessageBox.Show("Type an exact medicine name in the Search box first, then click this.",
                "Exact lookup", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        List<Medicine> found = _search.BinarySearchSorted("Name", target);
        BindResults(found);
        if (found.Count == 0)
            MessageBox.Show($"No medicine is named exactly \"{target}\".\n(Binary search finds exact names only — use the live filter for partial matches.)",
                "Exact lookup", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BindResults(List<Medicine> list)
    {
        var rows = list.Select(m =>
        {
            decimal effective = _promos.GetEffectivePrice(m);
            var promo = _promos.GetActivePromotion(m);
            return new MedicineRow
            {
                Id = m.Id,
                Name = m.Name,
                Category = m.CategoryName ?? "",
                Dosage = m.Dosage ?? "",
                Price = effective.ToString("0.00"),
                // Show the original price + discount when a promotion applies.
                Offer = promo is null ? "" : $"was {m.Price:0.00}  (-{promo.DiscountPercent:0}% )",
                Stock = m.StockQuantity,
                Prescription = m.RequiresPrescription ? "Yes" : "No"
            };
        }).ToList();

        _results.DataSource = rows;
        _results.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        if (_results.Columns["Id"] is { } id) id.Visible = false;
        SetCol(_results, "Name", "Name", 170);
        SetCol(_results, "Category", "Category", 100);
        SetCol(_results, "Dosage", "Dosage", 100);
        SetCol(_results, "Price", "Price (Rs.)", 85);
        SetCol(_results, "Offer", "Offer", 150);
        SetCol(_results, "Stock", "Stock", 60);
        SetCol(_results, "Prescription", "Prescription", 95);
    }

    private static void SetCol(DataGridView grid, string name, string header, int width)
    {
        if (grid.Columns[name] is { } c)
        {
            c.HeaderText = header;
            c.Width = width;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
        }
    }

    private static decimal ParsePrice(string text, decimal fallback) =>
        decimal.TryParse(text?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value) && value >= 0
            ? value : fallback;

    // ---------------- cart ----------------

    private void AddSelectedToCart()
    {
        if (_results.CurrentRow?.DataBoundItem is not MedicineRow dto)
        {
            MessageBox.Show("Please select a medicine first.", "No selection",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Medicine? medicine = _inStock.FirstOrDefault(m => m.Id == dto.Id);
        if (medicine is null) return;

        // Add at the effective (promotion-aware) price.
        _cart.Add(medicine, (int)_numQty.Value, _promos.GetEffectivePrice(medicine));
        RefreshCart();
    }

    private void RemoveSelectedFromCart()
    {
        if (_cartGrid.CurrentRow?.Cells["MedicineId"].Value is int medId)
        {
            _cart.Remove(medId);
            RefreshCart();
        }
    }

    /// <summary>Rebuilds the cart grid from the cart service and updates the total.</summary>
    private void RefreshCart()
    {
        _cartGrid.Rows.Clear();
        if (_cartGrid.Columns.Count == 0)
        {
            _cartGrid.Columns.Add("MedicineId", "MedicineId");
            _cartGrid.Columns.Add("Name", "Medicine");
            _cartGrid.Columns.Add("Qty", "Qty");
            _cartGrid.Columns.Add("Unit", "Unit");
            _cartGrid.Columns.Add("Subtotal", "Subtotal");
            _cartGrid.Columns["MedicineId"]!.Visible = false;
            _cartGrid.Columns["Name"]!.Width = 200;
            _cartGrid.Columns["Qty"]!.Width = 60;
            _cartGrid.Columns["Unit"]!.Width = 80;
            _cartGrid.Columns["Subtotal"]!.Width = 90;
            // Only the quantity column can be edited.
            foreach (DataGridViewColumn col in _cartGrid.Columns)
            {
                col.ReadOnly = col.Name != "Qty";
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        foreach (var item in _cart.Items)
        {
            _cartGrid.Rows.Add(
                item.Medicine.Id,
                item.Medicine.Name,
                item.Quantity,
                item.UnitPrice.ToString("0.00"),
                item.Subtotal.ToString("0.00"));
        }

        _lblTotal.Text = $"Total: Rs. {_cart.Total():0.00}";
    }

    /// <summary>Validates that an edited quantity is a whole number within 1..available stock.</summary>
    private void CartGrid_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        if (_cartGrid.Columns[e.ColumnIndex].Name != "Qty")
            return;
        if (_cartGrid.Rows[e.RowIndex].Cells["MedicineId"].Value is not int medId)
            return;

        var item = _cart.Items.FirstOrDefault(i => i.Medicine.Id == medId);
        if (item is null) return;

        if (!int.TryParse(e.FormattedValue?.ToString(), out int qty) || qty < 1)
        {
            MessageBox.Show("Quantity must be a whole number of at least 1.", "Invalid quantity",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.Cancel = true;
        }
        else if (qty > item.Medicine.StockQuantity)
        {
            MessageBox.Show($"Only {item.Medicine.StockQuantity} of {item.Medicine.Name} are in stock.",
                "Not enough stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.Cancel = true;
        }
    }

    private void CartGrid_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (_cartGrid.Columns[e.ColumnIndex].Name != "Qty") return;
        if (_cartGrid.Rows[e.RowIndex].Cells["MedicineId"].Value is not int medId) return;

        if (int.TryParse(_cartGrid.Rows[e.RowIndex].Cells["Qty"].Value?.ToString(), out int qty))
        {
            _cart.UpdateQuantity(medId, qty);
            RefreshCart();
        }
    }

    // ---------------- placing the order ----------------

    private void PlaceOrder()
    {
        if (_cart.IsEmpty)
        {
            MessageBox.Show("Your cart is empty.", "Nothing to order",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // If anything needs a prescription, ask for the file before continuing.
        string? prescriptionPath = null;
        if (_cart.RequiresPrescription)
        {
            MessageBox.Show("One or more items require a prescription. Please attach the prescription file.",
                "Prescription required", MessageBoxButtons.OK, MessageBoxIcon.Information);

            using var dialog = new OpenFileDialog
            {
                Title = "Attach prescription",
                Filter = "Documents and images (*.pdf;*.png;*.jpg;*.jpeg)|*.pdf;*.png;*.jpg;*.jpeg|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("Order cancelled — a prescription is required for one of the items.",
                    "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Copy the chosen file into the app's uploads folder so it is preserved for the admin.
            try
            {
                prescriptionPath = PrescriptionStorage.Save(dialog.FileName, _customer.Id);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show("Could not save the prescription file (it may be open or read-only).\n\n" + ex.Message,
                    "Upload failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        try
        {
            // Build the order and its items from the cart.
            var order = new Order
            {
                CustomerId = _customer.Id,
                OrderDate = DateTime.Now,
                Status = OrderStatus.Pending,
                PrescriptionFilePath = prescriptionPath
            };
            foreach (var item in _cart.Items)
            {
                order.AddItem(new OrderItem
                {
                    MedicineId = item.Medicine.Id,
                    MedicineNameSnapshot = item.Medicine.Name,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }

            _orders.Add(order);

            // If a prescription was attached, record it (linked to the first prescription-required
            // line) so an Admin can verify it before the order is marked ready for pickup.
            if (prescriptionPath is not null)
            {
                int idx = _cart.Items.ToList().FindIndex(i => i.Medicine.RequiresPrescription);
                int? orderItemId = idx >= 0 && order.Items[idx].Id > 0 ? order.Items[idx].Id : null;
                _prescriptions.Add(new Prescription
                {
                    CustomerId = _customer.Id,
                    OrderItemId = orderItemId,
                    FilePath = prescriptionPath,
                    UploadedDate = DateTime.Now,
                    Status = PrescriptionStatus.Pending
                });
            }

            // Reduce stock for each ordered medicine.
            foreach (var item in _cart.Items)
                _medicines.DecrementStock(item.Medicine.Id, item.Quantity);

            MessageBox.Show($"Order #{order.Id} placed successfully!\nTotal: Rs. {order.TotalAmount:0.00}",
                "Order placed", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _cart.Clear();
            LoadData();   // reload so stock numbers refresh
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error placing order", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private class MedicineRow
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Dosage { get; set; } = "";
        public string Price { get; set; } = "";
        public string Offer { get; set; } = "";
        public int Stock { get; set; }
        public string Prescription { get; set; } = "";
    }
}
