namespace SmartMedPharmacy.Models;

/// <summary>
/// An administrator. Inherits the staff details from <see cref="StaffMember"/> and gains the
/// day-to-day management powers of the pharmacy: managing medicines, orders and reports.
///
/// The action methods are declared here to describe what an Admin is responsible for. The
/// working logic lives in the service/repository and form layers from Phase 6 onward; these
/// are documented placeholders kept so the role's behaviour is visible on the class itself.
/// </summary>
public class Admin : StaffMember
{
    /// <summary>Returns this role's name. See <see cref="Person.GetRoleName"/>.</summary>
    public override string GetRoleName() => "Admin";

    /// <summary>
    /// The set of things an Admin may do. SuperAdmin overrides this to add more powers.
    /// </summary>
    public override List<string> GetPermissions() => new()
    {
        "ManageMedicines",
        "ManageCustomers",
        "ManageOrders",
        "GenerateReports",
        "ViewDashboard"
    };

    // --- Management actions (implemented via services/repositories in Phase 6+) ---

    public void AddMedicine(Medicine medicine) =>
        throw new NotImplementedException("Handled by MedicineRepository (Phase 6).");

    public void UpdateMedicine(Medicine medicine) =>
        throw new NotImplementedException("Handled by MedicineRepository (Phase 6).");

    public void DeleteMedicine(int medicineId) =>
        throw new NotImplementedException("Handled by MedicineRepository (Phase 6).");

    public void UpdateOrderStatus(int orderId, OrderStatus newStatus) =>
        throw new NotImplementedException("Handled by OrderRepository (Phase 6).");

    public ReportResult GenerateSalesReport(DateTime from, DateTime to) =>
        throw new NotImplementedException("Handled by SalesReportGenerator (Phase 7).");

    public ReportResult GenerateStockReport(DateTime from, DateTime to) =>
        throw new NotImplementedException("Handled by StockReportGenerator (Phase 7).");
}
