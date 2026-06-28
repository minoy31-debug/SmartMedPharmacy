namespace SmartMedPharmacy.Models;

/// <summary>
/// A customer's order. It is the "header" that groups one or more <see cref="OrderItem"/>
/// lines together, plus the order-wide details: who placed it, when, its current status and
/// its total. An order knows how to total itself up and how to change its own status.
/// </summary>
public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;

    /// <summary>Current state of the order. See <see cref="OrderStatus"/>.</summary>
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>The lines that make up this order.</summary>
    public List<OrderItem> Items { get; set; } = new();

    /// <summary>The grand total for the order.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Path to an uploaded prescription file, if the order needed one.</summary>
    public string? PrescriptionFilePath { get; set; }

    // Convenience display field filled by the data layer (customer name instead of raw id).
    public string? CustomerName { get; set; }

    /// <summary>
    /// Adds a line to the order, makes sure that line's subtotal is up to date, then refreshes
    /// the order total so the header always reflects its lines.
    /// </summary>
    public void AddItem(OrderItem item)
    {
        item.CalculateSubtotal();
        Items.Add(item);
        CalculateTotal();
    }

    /// <summary>
    /// Adds up every line's subtotal to produce the order total, stores it in
    /// <see cref="TotalAmount"/> and returns it.
    /// </summary>
    public decimal CalculateTotal()
    {
        decimal total = 0m;
        foreach (var item in Items)
            total += item.CalculateSubtotal();

        TotalAmount = total;
        return TotalAmount;
    }

    /// <summary>
    /// Moves the order to a new status. Returns true if the change was allowed. A Delivered or
    /// Cancelled order is "final" and cannot be moved again without a deliberate override — this
    /// guards against accidental status changes (the UI asks for confirmation before forcing it).
    /// </summary>
    public bool UpdateStatus(OrderStatus newStatus, bool forceOverrideFinalState = false)
    {
        bool isFinal = Status is OrderStatus.Delivered or OrderStatus.Cancelled;
        if (isFinal && !forceOverrideFinalState)
            return false;

        Status = newStatus;
        return true;
    }
}
