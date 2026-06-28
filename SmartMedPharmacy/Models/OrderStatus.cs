namespace SmartMedPharmacy.Models;

/// <summary>
/// The lifecycle states an order can be in. Using an enum (instead of loose strings) means
/// the compiler stops us from ever assigning an invalid status by mistake.
/// </summary>
public enum OrderStatus
{
    /// <summary>Order placed, not yet prepared.</summary>
    Pending,

    /// <summary>Order prepared and waiting for the customer to collect.</summary>
    ReadyForPickup,

    /// <summary>Order handed over / delivered to the customer.</summary>
    Delivered,

    /// <summary>Order cancelled.</summary>
    Cancelled
}
