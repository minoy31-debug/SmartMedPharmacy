using System.Globalization;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;
using SmartMedPharmacy.Models.Interfaces;

namespace SmartMedPharmacy.Services;

/// <summary>
/// Produces a sales report for a date range: the total revenue and a line for each order in
/// that range (cancelled orders are excluded from revenue). It implements
/// <see cref="IReportGenerator"/>, so the Reports screen can use it interchangeably with the
/// other report generators — a clear, small example of polymorphism.
///
/// Each row in the result is a tab-separated set of values; the Reports form splits them into
/// grid columns using <see cref="ReportResult.Columns"/> as the headers.
/// </summary>
public class SalesReportGenerator : IReportGenerator
{
    private readonly OrderRepository _orders;

    public SalesReportGenerator(OrderRepository? orders = null)
    {
        _orders = orders ?? new OrderRepository();
    }

    public string ReportName => "Sales Report";

    public ReportResult Generate(DateTime from, DateTime to)
    {
        // Match the whole of the "to" day by comparing against its date.
        DateTime fromDate = from.Date;
        DateTime toDate = to.Date;

        var inRange = _orders.GetAll()
            .Where(o => o.OrderDate.Date >= fromDate && o.OrderDate.Date <= toDate)
            .OrderBy(o => o.OrderDate)
            .ToList();

        decimal revenue = inRange
            .Where(o => o.Status != OrderStatus.Cancelled)
            .Sum(o => o.TotalAmount);

        var result = new ReportResult
        {
            Title = $"Sales Report — {fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}",
            Columns = new List<string> { "Order #", "Customer", "Date", "Status", "Total (Rs.)" },
            Summary = $"Total revenue (excluding cancelled): Rs. {revenue.ToString("0.00", CultureInfo.InvariantCulture)}  ·  {inRange.Count} order(s)"
        };

        foreach (var o in inRange)
        {
            result.Rows.Add(string.Join('\t',
                o.Id,
                o.CustomerName,
                o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                o.Status,
                o.TotalAmount.ToString("0.00", CultureInfo.InvariantCulture)));
        }

        return result;
    }
}
