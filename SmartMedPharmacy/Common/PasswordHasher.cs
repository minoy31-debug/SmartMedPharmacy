using System.Security.Cryptography;
using System.Text;

namespace SmartMedPharmacy.Common;

/// <summary>
/// Turns a plain-text password into a fixed-length SHA-256 "hash" string before it is
/// ever stored in the database. We never keep the real password on disk — only this hash.
///
/// When a user logs in we hash whatever they typed and compare it to the stored hash.
/// If the two hashes match, the password was correct.
///
/// NOTE (for the reflective essay): SHA-256 on its own is a deliberate, scoped-down choice.
/// A production system would use a slow, salted algorithm such as bcrypt or PBKDF2. We are
/// aware of that limitation and chose simplicity for a 12-day coursework build.
/// </summary>
public static class PasswordHasher
{
    /// <summary>
    /// Hashes <paramref name="password"/> with SHA-256 and returns the result as a
    /// lowercase hexadecimal string (e.g. "a1b2c3...").
    /// </summary>
    public static string Hash(string password)
    {
        // Convert the text password into raw bytes, run SHA-256 over them, then turn the
        // resulting bytes back into a readable hex string for storage.
        byte[] inputBytes = Encoding.UTF8.GetBytes(password);
        byte[] hashBytes = SHA256.HashData(inputBytes);
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }

    /// <summary>
    /// Returns true if <paramref name="password"/> hashes to the same value as
    /// <paramref name="storedHash"/>. Used during login.
    /// </summary>
    public static bool Verify(string password, string storedHash)
    {
        string computed = Hash(password);
        // Ordinal, case-insensitive comparison of the two hex strings.
        return string.Equals(computed, storedHash, StringComparison.OrdinalIgnoreCase);
    }
}
