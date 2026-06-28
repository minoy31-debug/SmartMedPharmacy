using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Services;

/// <summary>
/// A simple in-memory shopping cart for the current customer session. It holds the medicines
/// the customer wants to buy and their quantities, enforces that a quantity never exceeds the
/// available stock, and can total itself up. It does not touch the database — turning the cart
/// into a saved order is done by the form when "Place Order" is clicked.
/// </summary>
public class CartService
{
    /// <summary>One line in the cart: a medicine, how many, and the price charged per unit.</summary>
    public class CartItem
    {
        public Medicine Medicine { get; init; } = null!;
        public int Quantity { get; set; }

        // The unit price actually charged — this is the effective (possibly promotion-discounted)
        // price decided when the item was added to the cart.
        public decimal UnitPrice { get; set; }
        public decimal Subtotal => UnitPrice * Quantity;
    }

    private readonly List<CartItem> _items = new();

    public IReadOnlyList<CartItem> Items => _items;
    public bool IsEmpty => _items.Count == 0;

    /// <summary>True if any item in the cart needs a prescription before it can be ordered.</summary>
    public bool RequiresPrescription => _items.Any(i => i.Medicine.RequiresPrescription);

    /// <summary>
    /// Adds a medicine to the cart at the given unit price (or increases its quantity if already
    /// present), never letting the quantity go above the available stock.
    /// </summary>
    public void Add(Medicine medicine, int quantity, decimal unitPrice)
    {
        if (quantity < 1) quantity = 1;

        CartItem? existing = _items.FirstOrDefault(i => i.Medicine.Id == medicine.Id);
        if (existing is not null)
            existing.Quantity = Math.Min(medicine.StockQuantity, existing.Quantity + quantity);
        else
            _items.Add(new CartItem { Medicine = medicine, Quantity = Math.Min(quantity, medicine.StockQuantity), UnitPrice = unitPrice });
    }

    /// <summary>Sets a line's quantity, clamped to the range 1..available stock.</summary>
    public void UpdateQuantity(int medicineId, int quantity)
    {
        CartItem? item = _items.FirstOrDefault(i => i.Medicine.Id == medicineId);
        if (item is not null)
            item.Quantity = Math.Clamp(quantity, 1, item.Medicine.StockQuantity);
    }

    public void Remove(int medicineId) => _items.RemoveAll(i => i.Medicine.Id == medicineId);

    public void Clear() => _items.Clear();

    /// <summary>The grand total of every line in the cart.</summary>
    public decimal Total() => _items.Sum(i => i.Subtotal);
}
