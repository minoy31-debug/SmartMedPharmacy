using Microsoft.Data.SqlClient;

namespace SmartMedPharmacy.Data;

/// <summary>
/// Central place that knows how to connect to the SQL Server database. Every repository opens
/// its connection through here, so the server/database details live in exactly one spot.
///
/// We connect to the local SQL Server Express instance using Windows authentication
/// (Trusted_Connection), so no username or password is stored in the app. If your SQL Server
/// instance has a different name, change <see cref="ServerInstance"/> below.
/// </summary>
public static class DbConnectionFactory
{
    /// <summary>The SQL Server instance to connect to (shown as the "Server name" in SSMS).</summary>
    public const string ServerInstance = @".\SQLEXPRESS";

    /// <summary>The database this application uses (created automatically on first run).</summary>
    public const string DatabaseName = "SmartMedPharmacy";

    /// <summary>Connection string to the application's own database.</summary>
    public static string ConnectionString { get; } =
        new SqlConnectionStringBuilder
        {
            DataSource = ServerInstance,
            InitialCatalog = DatabaseName,
            IntegratedSecurity = true,          // Windows authentication
            TrustServerCertificate = true,      // accept the local self-signed certificate
            Encrypt = false
        }.ConnectionString;

    /// <summary>
    /// Connection string to the built-in "master" database — used only once, to create our
    /// database if it does not exist yet.
    /// </summary>
    public static string MasterConnectionString { get; } =
        new SqlConnectionStringBuilder
        {
            DataSource = ServerInstance,
            InitialCatalog = "master",
            IntegratedSecurity = true,
            TrustServerCertificate = true,
            Encrypt = false
        }.ConnectionString;

    /// <summary>Creates a new connection to the application database and opens it ready for use.</summary>
    public static SqlConnection CreateOpenConnection()
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }
}
