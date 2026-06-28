namespace SmartMedPharmacy.Models;

/// <summary>
/// Represents one medicine product in the pharmacy's inventory. As well as plain data
/// (name, price, stock, expiry...), it carries small pieces of business logic that belong
/// naturally to a medicine: whether it is running low, whether it is about to expire, and
/// what its price becomes once a promotion is applied.
/// </summary>
public class Medicine
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string? Dosage { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int SupplierId { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public bool RequiresPrescription { get; set; }

    /// <summary>The stock level at or below which the medicine counts as "low" and should be re-ordered.</summary>
    public int ReorderLevel { get; set; } = 10;

    // Convenience display fields filled in by the data layer (names instead of raw ids).
    // They are not stored on the Medicines table; they come from joining Categories/Suppliers.
    public string? CategoryName { get; set; }
    public string? SupplierName { get; set; }

    /// <summary>
    /// True when current stock has fallen to or below the reorder level — i.e. time to restock.
    /// </summary>
    public bool IsLowStock() => StockQuantity <= ReorderLevel;

    /// <summary>
    /// True when the medicine expires within the next <paramref name="days"/> days (including
    /// any item already past its expiry date). Used to flag near-expiry stock.
    /// </summary>
    public bool IsExpiringSoon(int days)
    {
        if (ExpiryDate is null)
            return false;
        return ExpiryDate.Value.Date <= DateTime.Now.Date.AddDays(days);
    }

    /// <summary>
    /// Returns the price after applying <paramref name="promo"/>, if that promotion is valid
    /// right now and applies to this medicine. If there is no usable promotion, the normal
    /// price is returned unchanged.
    /// </summary>
    public decimal GetDiscountedPrice(Promotion? promo)
    {
        if (promo is null || !promo.IsValidNow())
            return Price;

        // The promotion must target either this exact medicine or this medicine's category.
        bool appliesToThis = promo.MedicineId == Id ||
                             (promo.CategoryId.HasValue && promo.CategoryId.Value == CategoryId);
        if (!appliesToThis)
            return Price;

        decimal discount = Price * (decimal)(promo.DiscountPercent / 100.0);
        return Math.Round(Price - discount, 2);
    }
}
