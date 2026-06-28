namespace SmartMedPharmacy.Models;

/// <summary>A medicine category (e.g. "Pain Relief"). Used to group and filter medicines.</summary>
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
