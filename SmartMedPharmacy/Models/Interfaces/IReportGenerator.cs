namespace SmartMedPharmacy.Models.Interfaces;

/// <summary>
/// A contract for any class that can produce a report for a date range. Both
/// <c>SalesReportGenerator</c> and <c>StockReportGenerator</c> (Phase 7) implement it, so the
/// Reports screen can hold a list of <see cref="IReportGenerator"/> and call
/// <see cref="Generate"/> on whichever the user picked — without knowing or caring which
/// concrete class it actually is. That is polymorphism in one small, clear example.
/// </summary>
public interface IReportGenerator
{
    /// <summary>A short name for the report, used to populate the report-chooser dropdown.</summary>
    string ReportName { get; }

    /// <summary>Builds the report for the given date range and returns it as a <see cref="ReportResult"/>.</summary>
    ReportResult Generate(DateTime from, DateTime to);
}
