using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;
using SmartMedPharmacy.Models.Interfaces;

namespace SmartMedPharmacy.Services;

/// <summary>
/// Produces a stock report: the current stock level of every medicine, flagging the ones that
/// are low on stock or expiring soon (using the expiry threshold from system settings). The
/// date-range parameters are ignored — current stock is a "right now" snapshot. Implements
/// <see cref="IReportGenerator"/> alongside the other report generators.
/// </summary>
public class StockReportGenerator : IReportGenerator
{
    private readonly MedicineRepository _medicines;
    private readonly SettingsService _settings;

    public StockReportGenerator(MedicineRepository? medicines = null, SettingsService? settings = null)
    {
        _medicines = medicines ?? new MedicineRepository();
        _settings = settings ?? new SettingsService();
    }

    public string ReportName => "Stock Report";

    public ReportResult Generate(DateTime from, DateTime to)
    {
        int threshold = _settings.GetExpiryWarningDays();
        var medicines = _medicines.GetAll().OrderBy(m => m.Name).ToList();

        int lowCount = 0, expiringCount = 0;

        var result = new ReportResult
        {
            Title = "Stock Report — current levels",
            Columns = new List<string> { "Name", "Category", "Stock", "Reorder Level", "Expiry", "Status" }
        };

        foreach (var m in medicines)
        {
            // Build a short status note for each medicine (it can be both low and expiring).
            var flags = new List<string>();
            if (m.IsLowStock()) { flags.Add("Low stock"); lowCount++; }
            if (m.IsExpiringSoon(threshold)) { flags.Add("Expiring soon"); expiringCount++; }
            string status = flags.Count == 0 ? "OK" : string.Join(", ", flags);

            result.Rows.Add(string.Join('\t',
                m.Name,
                m.CategoryName,
                m.StockQuantity,
                m.ReorderLevel,
                m.ExpiryDate?.ToString("yyyy-MM-dd") ?? "-",
                status));
        }

        result.Summary = $"{medicines.Count} medicine(s)  ·  {lowCount} low on stock  ·  {expiringCount} expiring within {threshold} days";
        return result;
    }
}
