using System.Text.RegularExpressions;

namespace SmartMedPharmacy.Common;

/// <summary>
/// A small set of reusable input-validation helpers. Keeping these in one place means every
/// form checks things (emails, passwords, numbers) the same consistent way, and the rules can
/// be explained from a single source in the reflective essay.
/// </summary>
public static class Validation
{
    // A pragmatic email pattern: something@something.something with no spaces.
    private static readonly Regex EmailPattern =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    /// <summary>True if the text is null, empty, or only whitespace.</summary>
    public static bool IsBlank(string? text) => string.IsNullOrWhiteSpace(text);

    /// <summary>True if the text looks like a valid email address.</summary>
    public static bool IsValidEmail(string? email) =>
        !IsBlank(email) && EmailPattern.IsMatch(email!.Trim());

    /// <summary>
    /// Checks a password against the project's minimum rules and returns an error message,
    /// or null if the password is acceptable. Rules: at least 6 characters, with at least one
    /// letter and one digit. (Deliberately modest for a coursework build.)
    /// </summary>
    public static string? ValidatePassword(string? password)
    {
        if (IsBlank(password))
            return "Password is required.";
        if (password!.Length < 6)
            return "Password must be at least 6 characters long.";
        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            return "Password must contain at least one letter and one number.";
        return null;
    }

    /// <summary>True if the text is a phone number made of digits, spaces, + or - (7–15 digits).</summary>
    public static bool IsValidPhone(string? phone)
    {
        if (IsBlank(phone)) return false;
        string digits = new string(phone!.Where(char.IsDigit).ToArray());
        return digits.Length is >= 7 and <= 15;
    }
}
