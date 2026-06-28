namespace SmartMedPharmacy.Common;

/// <summary>
/// A custom exception the data layer throws when a database operation fails. The raw
/// SqliteException is kept as the <see cref="Exception.InnerException"/> for debugging, while
/// the message on this exception is a friendly, human-readable sentence the UI can show.
///
/// Using our own exception type means the forms can catch exactly "a data problem" with a
/// single catch block, rather than catching every possible exception.
/// </summary>
public class DataAccessException : Exception
{
    public DataAccessException(string message, Exception inner)
        : base(message, inner)
    {
    }
}
