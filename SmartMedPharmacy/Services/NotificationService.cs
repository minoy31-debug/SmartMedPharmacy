using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Services;

/// <summary>
/// Works out which medicines are expiring soon, using the threshold configured in system
/// settings. The shell uses this to show staff a heads-up notice when they log in.
/// </summary>
public class NotificationService
{
    private readonly MedicineRepository _medicines;
    private readonly SettingsService _settings;

    public NotificationService(MedicineRepository? medicines = null, SettingsService? settings = null)
    {
        _medicines = medicines ?? new MedicineRepository();
        _settings = settings ?? new SettingsService();
    }

    /// <summary>Returns the medicines expiring within the configured threshold (soonest first).</summary>
    public List<Medicine> GetExpiringSoon()
    {
        int threshold = _settings.GetExpiryWarningDays();
        return _medicines.GetAll()
            .Where(m => m.IsExpiringSoon(threshold))
            .OrderBy(m => m.ExpiryDate)
            .ToList();
    }

    /// <summary>Builds a short, human-readable notice listing the expiring medicines, or null if none.</summary>
    public string? BuildExpiryNotice()
    {
        var expiring = GetExpiringSoon();
        if (expiring.Count == 0)
            return null;

        var lines = expiring
            .Take(10)
            .Select(m => $"  • {m.Name} — expires {m.ExpiryDate:yyyy-MM-dd} (stock {m.StockQuantity})");

        string more = expiring.Count > 10 ? $"\n  ...and {expiring.Count - 10} more." : "";
        return $"{expiring.Count} medicine(s) are expiring soon:\n\n{string.Join('\n', lines)}{more}";
    }
}
