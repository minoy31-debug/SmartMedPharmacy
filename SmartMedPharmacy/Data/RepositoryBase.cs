using Microsoft.Data.SqlClient;
using SmartMedPharmacy.Common;

namespace SmartMedPharmacy.Data;

/// <summary>
/// A shared base class for every repository. It provides two kinds of help so the individual
/// repositories stay short and consistent:
///   1. <see cref="Run{T}"/> — wraps a database operation so any low-level SqlException is turned
///      into a friendly <see cref="DataAccessException"/> (so a DB error never crashes the app
///      with a raw stack trace).
///   2. Small "read this column safely" helpers (GetString, GetInt, GetDateTime, ...) that deal
///      with NULLs and value conversions in one place.
///
/// All SQL in the subclasses uses parameters (@name) rather than gluing values into the query
/// text, which is what prevents SQL-injection attacks.
/// </summary>
public abstract class RepositoryBase
{
    /// <summary>Runs a database operation that returns a value, wrapping failures.</summary>
    protected static T Run<T>(string whatWeWereDoing, Func<T> operation)
    {
        try
        {
            return operation();
        }
        catch (SqlException ex)
        {
            throw new DataAccessException(
                $"A database error occurred while {whatWeWereDoing}. Please try again.", ex);
        }
    }

    /// <summary>Runs a database operation that returns nothing, wrapping failures.</summary>
    protected static void Run(string whatWeWereDoing, Action operation)
    {
        Run<object?>(whatWeWereDoing, () =>
        {
            operation();
            return null;
        });
    }

    // ---------- safe column readers (handle DBNull and value conversions) ----------

    protected static string GetString(SqlDataReader r, string column)
    {
        int i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? string.Empty : r.GetValue(i).ToString() ?? string.Empty;
    }

    protected static string? GetNullableString(SqlDataReader r, string column)
    {
        int i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? null : r.GetValue(i).ToString();
    }

    protected static int GetInt(SqlDataReader r, string column)
    {
        int i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? 0 : Convert.ToInt32(r.GetValue(i));
    }

    protected static int? GetNullableInt(SqlDataReader r, string column)
    {
        int i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? null : Convert.ToInt32(r.GetValue(i));
    }

    /// <summary>Reads a money/number column as a decimal.</summary>
    protected static decimal GetDecimal(SqlDataReader r, string column)
    {
        int i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? 0m : Convert.ToDecimal(r.GetValue(i));
    }

    protected static double GetDouble(SqlDataReader r, string column)
    {
        int i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? 0d : Convert.ToDouble(r.GetValue(i));
    }

    /// <summary>Reads a BIT (0/1) column as a bool.</summary>
    protected static bool GetBool(SqlDataReader r, string column)
    {
        int i = r.GetOrdinal(column);
        return !r.IsDBNull(i) && Convert.ToBoolean(r.GetValue(i));
    }

    /// <summary>Reads a DATETIME column. Returns DateTime.MinValue if missing.</summary>
    protected static DateTime GetDateTime(SqlDataReader r, string column)
    {
        return GetNullableDateTime(r, column) ?? DateTime.MinValue;
    }

    /// <summary>Reads a nullable DATETIME column.</summary>
    protected static DateTime? GetNullableDateTime(SqlDataReader r, string column)
    {
        int i = r.GetOrdinal(column);
        return r.IsDBNull(i) ? null : Convert.ToDateTime(r.GetValue(i));
    }

    /// <summary>Formats a date the same way everywhere we write one to the database.</summary>
    protected static string FormatDate(DateTime value) => value.ToString("yyyy-MM-dd HH:mm:ss");
    protected static string FormatDateOnly(DateTime value) => value.ToString("yyyy-MM-dd");
}
