using System.Globalization;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;
using SmartMedPharmacy.Models.Interfaces;

namespace SmartMedPharmacy.Services;

/// <summary>
/// Produces a customer order-history report for a date range: one line per customer who placed
/// orders in that range, showing how many orders they placed and how much they spent. A third
/// <see cref="IReportGenerator"/> implementation used by the Reports screen.
/// </summary>
public class CustomerOrderHistoryReportGenerator : IReportGenerator
{
    private readonly OrderRepository _orders;

    public CustomerOrderHistoryReportGenerator(OrderRepository? orders = null)
    {
        _orders = orders ?? new OrderRepository();
    }

    public string ReportName => "Customer Order History";

    public ReportResult Generate(DateTime from, DateTime to)
    {
        DateTime fromDate = from.Date;
        DateTime toDate = to.Date;

        var inRange = _orders.GetAll()
            .Where(o => o.OrderDate.Date >= fromDate && o.OrderDate.Date <= toDate)
            .ToList();

        // Group the orders by customer and total them up.
        var perCustomer = inRange
            .GroupBy(o => o.CustomerName ?? "(unknown)")
            .Select(g => new
            {
                Customer = g.Key,
                Orders = g.Count(),
                Spent = g.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalAmount)
            })
            .OrderByDescending(x => x.Spent)
            .ToList();

        var result = new ReportResult
        {
            Title = $"Customer Order History — {fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}",
            Columns = new List<string> { "Customer", "Orders", "Total Spent (Rs.)" },
            Summary = $"{perCustomer.Count} customer(s)  ·  {inRange.Count} order(s) in range"
        };

        foreach (var row in perCustomer)
        {
            result.Rows.Add(string.Join('\t',
                row.Customer,
                row.Orders,
                row.Spent.ToString("0.00", CultureInfo.InvariantCulture)));
        }

        return result;
    }
}
