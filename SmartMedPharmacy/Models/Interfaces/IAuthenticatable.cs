namespace SmartMedPharmacy.Models.Interfaces;

/// <summary>
/// A contract for "something that can authenticate a user". An interface lists WHAT must be
/// possible without saying HOW. Here, any class that handles logins must provide a Login
/// method. The AuthService (Phase 4) implements this; the login form depends on the interface,
/// not the concrete service, which keeps the UI loosely coupled to the auth logic.
/// </summary>
public interface IAuthenticatable
{
    /// <summary>
    /// Attempts to log a user in. Returns the matching <see cref="Person"/> (as their real
    /// role type) on success, or null if the email/password is wrong or the account is inactive.
    /// </summary>
    Person? Login(string email, string password);
}
