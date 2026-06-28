namespace SmartMedPharmacy.Data;

/// <summary>
/// Reads and writes simple key/value system settings (the Settings table). Each setting is one
/// row, e.g. Key="ExpiryWarningDays", Value="30".
/// </summary>
public class SettingsRepository : RepositoryBase
{
    /// <summary>Returns the stored value for a key, or null if the key does not exist.</summary>
    public string? GetValue(string key)
    {
        return Run("reading a system setting", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            // Key and Value are reserved words in SQL Server, so they are wrapped in [brackets].
            command.CommandText = "SELECT [Value] FROM Settings WHERE [Key] = @key;";
            command.Parameters.AddWithValue("@key", key);
            object? result = command.ExecuteScalar();
            return result?.ToString();
        });
    }

    /// <summary>Inserts or updates a setting (UPSERT on the Key primary key).</summary>
    public void SetValue(string key, string value)
    {
        Run("saving a system setting", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            // SQL Server upsert: update the row if the key exists, otherwise insert it.
            command.CommandText = @"
IF EXISTS (SELECT 1 FROM Settings WHERE [Key] = @key)
    UPDATE Settings SET [Value] = @value WHERE [Key] = @key;
ELSE
    INSERT INTO Settings ([Key], [Value]) VALUES (@key, @value);";
            command.Parameters.AddWithValue("@key", key);
            command.Parameters.AddWithValue("@value", value);
            command.ExecuteNonQuery();
        });
    }
}
