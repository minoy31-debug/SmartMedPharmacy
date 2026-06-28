using SmartMedPharmacy.Common;

namespace SmartMedPharmacy.Models;

/// <summary>
/// The abstract base class for every kind of user in the system. It holds the things that
/// ALL users share — identity, contact details and login credentials — so that we never
/// repeat those properties in each subclass.
///
/// "abstract" means you can never create a plain <c>Person</c> on its own; you only ever
/// create one of its concrete subclasses (<see cref="Customer"/>, <see cref="Admin"/>,
/// <see cref="SuperAdmin"/>). This models the real world: there is no generic "person"
/// who logs in — they are always a specific role.
/// </summary>
public abstract class Person
{
    /// <summary>Database primary key. 0 until the record has been saved.</summary>
    public int Id { get; set; }

    /// <summary>The person's full display name.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Login identifier; unique across all users.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Contact phone number (optional).</summary>
    public string? Phone { get; set; }

    /// <summary>The SHA-256 hash of the password — never the password itself.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>When this account was created.</summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>False if the account has been deactivated (cannot log in).</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Hashes the supplied plain-text password and checks it against the stored hash.
    /// Returns true when the password is correct. This is shared login behaviour, so it
    /// lives once here on the base class rather than in each role.
    /// </summary>
    public bool VerifyPassword(string password)
    {
        return PasswordHasher.Verify(password, PasswordHash);
    }

    /// <summary>
    /// Returns the role name as text ("SuperAdmin", "Admin", "Customer"). It is abstract,
    /// so every concrete subclass MUST provide its own answer. This is a simple, clear
    /// example of polymorphism: the same call gives a different result per actual type.
    /// </summary>
    public abstract string GetRoleName();
}
