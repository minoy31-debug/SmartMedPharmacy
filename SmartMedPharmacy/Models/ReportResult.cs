namespace SmartMedPharmacy.Models;

/// <summary>
/// A simple, generic container for the output of any report. Every report — sales, stock,
/// order history — produces a title and a list of text rows, so a single result type can be
/// shown by one Reports screen regardless of which report generated it.
/// </summary>
public class ReportResult
{
    /// <summary>A heading describing the report (e.g. "Sales Report: 01 Jun – 30 Jun").</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Optional column headers for the rows below.</summary>
    public List<string> Columns { get; set; } = new();

    /// <summary>The report's data rows, each already formatted as display text.</summary>
    public List<string> Rows { get; set; } = new();

    /// <summary>An optional one-line summary shown under the title (e.g. "Total revenue: Rs. 12,500").</summary>
    public string? Summary { get; set; }
}
