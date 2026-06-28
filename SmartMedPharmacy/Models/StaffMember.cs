namespace SmartMedPharmacy.Models;

/// <summary>
/// An abstract base for anyone who WORKS at the pharmacy (as opposed to a customer who buys
/// from it). It adds staff-only details on top of <see cref="Person"/>: an employee id and
/// a hire date.
///
/// It is abstract because "a generic staff member" is not a real login type — every staff
/// member is specifically an <see cref="Admin"/> or a <see cref="SuperAdmin"/>. This is the
/// middle link in the inheritance chain: Person -> StaffMember -> Admin -> SuperAdmin.
/// </summary>
public abstract class StaffMember : Person
{
    /// <summary>The staff member's employee identifier (e.g. "EMP-0001").</summary>
    public string? EmployeeId { get; set; }

    /// <summary>The date the staff member was hired.</summary>
    public DateTime HireDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Returns the list of permissions this staff role is allowed to perform. Abstract so
    /// each concrete staff role spells out its own powers — Admin and SuperAdmin differ here.
    /// </summary>
    public abstract List<string> GetPermissions();
}
