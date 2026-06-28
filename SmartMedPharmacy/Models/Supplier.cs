namespace SmartMedPharmacy.Models;

/// <summary>A medicine supplier the pharmacy buys stock from.</summary>
public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactInfo { get; set; }
}
