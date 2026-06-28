namespace SmartMedPharmacy.Models;

/// <summary>
/// A super administrator. A SuperAdmin <em>is</em> an <see cref="Admin"/> (so it inherits every
/// admin power) and adds the ability to manage other admin accounts and system-wide settings.
///
/// This is the top of the four-level inheritance chain:
/// Person -> StaffMember -> Admin -> SuperAdmin. It is a deliberate design extension beyond
/// the base brief (which only required Admin and Customer) — worth calling out in the essay.
/// </summary>
public class SuperAdmin : Admin
{
    /// <summary>Returns this role's name. See <see cref="Person.GetRoleName"/>.</summary>
    public override string GetRoleName() => "SuperAdmin";

    /// <summary>
    /// Extends the Admin permission set with the extra powers only a SuperAdmin has. We take
    /// the base Admin permissions and add to them, so we never duplicate the shared list.
    /// </summary>
    public override List<string> GetPermissions()
    {
        var permissions = base.GetPermissions();
        permissions.Add("ManageAdmins");
        permissions.Add("ConfigureSystemSettings");
        return permissions;
    }

    // --- SuperAdmin-only actions (implemented via UserRepository/Settings in Phase 5) ---

    public void CreateAdminAccount(Admin newAdmin) =>
        throw new NotImplementedException("Handled by UserRepository (Phase 5).");

    public void DeactivateAdminAccount(int adminId) =>
        throw new NotImplementedException("Handled by UserRepository (Phase 5).");

    public void ConfigureSystemSettings(string key, string value) =>
        throw new NotImplementedException("Handled by the Settings store (Phase 5).");
}
