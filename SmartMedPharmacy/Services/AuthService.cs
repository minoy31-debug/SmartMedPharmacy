using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;
using SmartMedPharmacy.Models.Interfaces;

namespace SmartMedPharmacy.Services;

/// <summary>
/// Handles signing users in and registering new customers. It implements
/// <see cref="IAuthenticatable"/>, so the login form depends on the interface (the "what")
/// and not on this concrete class (the "how"). All password comparison is done via the hash —
/// the plain password is never stored or compared directly.
/// </summary>
public class AuthService : IAuthenticatable
{
    private readonly UserRepository _users;

    public AuthService(UserRepository? users = null)
    {
        // Default to a real repository, but allow one to be injected (useful for testing).
        _users = users ?? new UserRepository();
    }

    /// <summary>
    /// Attempts to log a user in. Returns the matching user (typed as SuperAdmin/Admin/Customer)
    /// on success, or null if the email is unknown, the password is wrong, or the account has
    /// been deactivated. Returning the typed user lets the shell show the right menu.
    /// </summary>
    public Person? Login(string email, string password)
    {
        if (Validation.IsBlank(email) || Validation.IsBlank(password))
            return null;

        Person? user = _users.GetByEmail(email.Trim());
        if (user is null)
            return null;

        if (!user.IsActive)
            return null; // deactivated accounts cannot log in

        return user.VerifyPassword(password) ? user : null;
    }

    /// <summary>
    /// The reason a login attempt failed, as a friendly message — so the form can tell the user
    /// "account deactivated" versus "wrong email or password" without leaking which is which to
    /// an attacker beyond what is helpful.
    /// </summary>
    public string GetLoginError(string email, string password)
    {
        Person? user = _users.GetByEmail(email.Trim());
        if (user is not null && !user.IsActive)
            return "This account has been deactivated. Please contact an administrator.";
        return "Incorrect email or password. Please try again.";
    }

    /// <summary>
    /// Registers a brand-new customer. Hashes the password, saves the record, and returns the
    /// saved <see cref="Customer"/>. Assumes the caller has already validated the inputs and
    /// checked the email is not taken (the form does this so it can show field-specific errors).
    /// </summary>
    public Customer RegisterCustomer(string fullName, string email, string? phone, string? address, string password)
    {
        var customer = new Customer
        {
            FullName = fullName.Trim(),
            Email = email.Trim(),
            Phone = phone?.Trim(),
            Address = address?.Trim(),
            PasswordHash = PasswordHasher.Hash(password),
            CreatedDate = DateTime.Now,
            IsActive = true
        };

        _users.Add(customer);
        return customer;
    }

    /// <summary>True if an account already exists with this email.</summary>
    public bool IsEmailRegistered(string email) => _users.EmailExists(email.Trim());
}
