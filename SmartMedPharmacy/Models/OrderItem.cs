namespace SmartMedPharmacy.Models;

/// <summary>
/// One line on an order: a specific medicine, a quantity, and the price at the time of sale.
///
/// <see cref="MedicineNameSnapshot"/> deliberately stores a COPY of the medicine's name as it
/// was when the order was placed. If the medicine is later renamed or deleted, this historical
/// order still reads correctly — a small but real data-design decision worth noting in the essay.
/// </summary>
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int MedicineId { get; set; }

    /// <summary>The medicine's name copied at order time (see class summary).</summary>
    public string MedicineNameSnapshot { get; set; } = string.Empty;

    public int Quantity { get; set; }

    /// <summary>The price per unit charged for this line (also a point-in-time snapshot).</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Quantity × UnitPrice. Kept as a stored value but recalculated by <see cref="CalculateSubtotal"/>.</summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Recalculates and returns the line subtotal (quantity × unit price), updating
    /// <see cref="Subtotal"/> so the stored value always matches the inputs.
    /// </summary>
    public decimal CalculateSubtotal()
    {
        Subtotal = Quantity * UnitPrice;
        return Subtotal;
    }
}
