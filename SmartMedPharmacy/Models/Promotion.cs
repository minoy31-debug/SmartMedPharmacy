namespace SmartMedPharmacy.Models;

/// <summary>
/// A time-limited discount. A promotion can target a single medicine (via
/// <see cref="MedicineId"/>) or a whole category (via <see cref="CategoryId"/>), and only
/// counts while it is switched on and today's date falls inside its start/end window.
/// </summary>
public class Promotion
{
    public int Id { get; set; }

    /// <summary>The specific medicine this promotion applies to, if any.</summary>
    public int? MedicineId { get; set; }

    /// <summary>The category this promotion applies to, if any.</summary>
    public int? CategoryId { get; set; }

    /// <summary>The percentage taken off the price (e.g. 15 means 15% off).</summary>
    public double DiscountPercent { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    /// <summary>Master on/off switch for the promotion.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// True only if the promotion is switched on AND today is within its date window. This is
    /// the single check the rest of the app uses before applying any discount.
    /// </summary>
    public bool IsValidNow()
    {
        DateTime today = DateTime.Now.Date;
        return IsActive && StartDate.Date <= today && today <= EndDate.Date;
    }
}
