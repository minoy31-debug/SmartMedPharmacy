using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Services;

/// <summary>
/// Calculates the figures shown on the dashboard charts by reading orders and medicines from the
/// database and grouping/summing them in memory. Cancelled orders are excluded from revenue.
/// </summary>
public class DashboardStatsService
{
    private readonly OrderRepository _orders;
    private readonly MedicineRepository _medicines;

    public DashboardStatsService(OrderRepository? orders = null, MedicineRepository? medicines = null)
    {
        _orders = orders ?? new OrderRepository();
        _medicines = medicines ?? new MedicineRepository();
    }

    /// <summary>Total revenue per product (the top <paramref name="top"/> sellers), for the pie chart.</summary>
    public List<(string Label, double Value)> GetSalesByProduct(int top = 6)
    {
        return _orders.GetAll()
            .Where(o => o.Status != OrderStatus.Cancelled)
            .SelectMany(o => o.Items)
            .GroupBy(i => i.MedicineNameSnapshot)
            .Select(group => (group.Key, (double)group.Sum(i => i.Subtotal)))
            .OrderByDescending(x => x.Item2)
            .Take(top)
            .ToList();
    }

    /// <summary>Current stock level per medicine (the top <paramref name="top"/> by stock), for the bar chart.</summary>
    public List<(string Label, double Value)> GetStockByItem(int top = 8)
    {
        return _medicines.GetAll()
            .OrderByDescending(m => m.StockQuantity)
            .Take(top)
            .Select(m => (m.Name, (double)m.StockQuantity))
            .ToList();
    }

    /// <summary>Revenue for each of the last <paramref name="months"/> months, oldest first, for the bar chart.</summary>
    public List<(string Label, double Value)> GetRevenueByMonth(int months = 6)
    {
        var orders = _orders.GetAll()
            .Where(o => o.Status != OrderStatus.Cancelled)
            .ToList();

        var result = new List<(string, double)>();
        DateTime thisMonth = new(DateTime.Now.Year, DateTime.Now.Month, 1);

        for (int back = months - 1; back >= 0; back--)
        {
            DateTime month = thisMonth.AddMonths(-back);
            double revenue = orders
                .Where(o => o.OrderDate.Year == month.Year && o.OrderDate.Month == month.Month)
                .Sum(o => (double)o.TotalAmount);
            result.Add((month.ToString("MMM yy"), revenue));
        }
        return result;
    }
}
