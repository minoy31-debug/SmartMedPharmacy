using System.Data;
using Microsoft.Data.SqlClient;
using SmartMedPharmacy.Common;

namespace SmartMedPharmacy.Data;

/// <summary>
/// Responsible for preparing the SQL Server database the first time the app runs:
///   1. Creating the SmartMedPharmacy database if it does not exist yet.
///   2. Creating all tables.
///   3. Seeding starter data (a Super Admin login, categories, suppliers, medicines).
///
/// It runs once at startup, before any form opens. It is safe to run every time: database and
/// table creation are guarded with "IF NOT EXISTS", and seeding only happens when a table is empty.
/// </summary>
public static class DbInitializer
{
    /// <summary>Entry point called from Program.cs at startup.</summary>
    public static void Initialize()
    {
        EnsureDatabaseExists();

        using var connection = DbConnectionFactory.CreateOpenConnection();
        CreateTables(connection);
        SeedData(connection);
    }

    /// <summary>Creates the application database on the server if it is not there yet.</summary>
    private static void EnsureDatabaseExists()
    {
        using var connection = new SqlConnection(DbConnectionFactory.MasterConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            $"IF DB_ID(N'{DbConnectionFactory.DatabaseName}') IS NULL CREATE DATABASE [{DbConnectionFactory.DatabaseName}];";
        command.ExecuteNonQuery();
    }

    /// <summary>Creates every table the app needs (only if it does not already exist).</summary>
    private static void CreateTables(SqlConnection connection)
    {
        const string schema = @"
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Role NVARCHAR(20) NOT NULL CHECK(Role IN ('SuperAdmin','Admin','Customer')),
    FullName NVARCHAR(200) NOT NULL,
    Email NVARCHAR(200) NOT NULL UNIQUE,
    Phone NVARCHAR(40) NULL,
    PasswordHash NVARCHAR(200) NOT NULL,
    Address NVARCHAR(400) NULL,
    EmployeeId NVARCHAR(40) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL
);

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
CREATE TABLE Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE
);

IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
CREATE TABLE Suppliers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    ContactInfo NVARCHAR(400) NULL
);

IF OBJECT_ID(N'dbo.Medicines', N'U') IS NULL
CREATE TABLE Medicines (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    CategoryId INT NULL REFERENCES Categories(Id),
    Dosage NVARCHAR(100) NULL,
    Price FLOAT NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0,
    SupplierId INT NULL REFERENCES Suppliers(Id),
    ExpiryDate DATETIME NULL,
    RequiresPrescription BIT NOT NULL DEFAULT 0,
    ReorderLevel INT NOT NULL DEFAULT 10
);

IF OBJECT_ID(N'dbo.Promotions', N'U') IS NULL
CREATE TABLE Promotions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MedicineId INT NULL REFERENCES Medicines(Id),
    CategoryId INT NULL REFERENCES Categories(Id),
    DiscountPercent FLOAT NOT NULL,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
CREATE TABLE Orders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL REFERENCES Users(Id),
    OrderDate DATETIME NOT NULL,
    Status NVARCHAR(40) NOT NULL DEFAULT 'Pending',
    TotalAmount FLOAT NOT NULL DEFAULT 0,
    PrescriptionFilePath NVARCHAR(400) NULL
);

IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
CREATE TABLE OrderItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL REFERENCES Orders(Id),
    MedicineId INT NOT NULL REFERENCES Medicines(Id),
    MedicineNameSnapshot NVARCHAR(200) NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice FLOAT NOT NULL,
    Subtotal FLOAT NOT NULL
);

IF OBJECT_ID(N'dbo.Prescriptions', N'U') IS NULL
CREATE TABLE Prescriptions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL REFERENCES Users(Id),
    OrderItemId INT NULL REFERENCES OrderItems(Id),
    FilePath NVARCHAR(400) NOT NULL,
    UploadedDate DATETIME NOT NULL,
    Status NVARCHAR(40) NOT NULL DEFAULT 'Pending',
    VerifiedByAdminId INT NULL REFERENCES Users(Id)
);

IF OBJECT_ID(N'dbo.Settings', N'U') IS NULL
CREATE TABLE Settings (
    [Key] NVARCHAR(100) PRIMARY KEY,
    [Value] NVARCHAR(400) NOT NULL
);";

        using var command = connection.CreateCommand();
        command.CommandText = schema;
        command.ExecuteNonQuery();
    }

    /// <summary>Inserts starter data, but only into tables that are currently empty.</summary>
    private static void SeedData(SqlConnection connection)
    {
        SeedSuperAdmin(connection);
        SeedCategoriesAndSuppliers(connection);
        SeedMedicines(connection);
        SeedSettings(connection);
    }

    private static void SeedSuperAdmin(SqlConnection connection)
    {
        if (CountRows(connection, "Users") > 0)
            return;

        using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO Users (Role, FullName, Email, Phone, PasswordHash, EmployeeId, IsActive, CreatedDate)
VALUES ('SuperAdmin', @name, @email, @phone, @hash, @empId, 1, @created);";
        command.Parameters.AddWithValue("@name", "System Super Admin");
        command.Parameters.AddWithValue("@email", "superadmin@smartmed.com");
        command.Parameters.AddWithValue("@phone", "0000000000");
        command.Parameters.AddWithValue("@hash", PasswordHasher.Hash("Admin@123"));
        command.Parameters.AddWithValue("@empId", "EMP-0001");
        command.Parameters.AddWithValue("@created", DateTime.Now);
        command.ExecuteNonQuery();
    }

    private static void SeedCategoriesAndSuppliers(SqlConnection connection)
    {
        if (CountRows(connection, "Categories") == 0)
        {
            InsertNamed(connection, "INSERT INTO Categories (Name) VALUES (@v);",
                "Pain Relief", "Antibiotics", "Vitamins");
        }

        if (CountRows(connection, "Suppliers") == 0)
        {
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Suppliers (Name, ContactInfo) VALUES (@name, @contact);";
            var nameParam = command.Parameters.Add("@name", SqlDbType.NVarChar, 200);
            var contactParam = command.Parameters.Add("@contact", SqlDbType.NVarChar, 400);

            (string Name, string Contact)[] suppliers =
            {
                ("MediSource Lanka", "supplier1@medisource.lk / 011-2345678"),
                ("PharmaPlus Distributors", "contact@pharmaplus.lk / 011-8765432")
            };
            foreach (var (name, contact) in suppliers)
            {
                nameParam.Value = name;
                contactParam.Value = contact;
                command.ExecuteNonQuery();
            }
        }
    }

    private static void SeedMedicines(SqlConnection connection)
    {
        if (CountRows(connection, "Medicines") > 0)
            return;

        int painRelief = GetId(connection, "SELECT Id FROM Categories WHERE Name = 'Pain Relief'");
        int antibiotics = GetId(connection, "SELECT Id FROM Categories WHERE Name = 'Antibiotics'");
        int vitamins = GetId(connection, "SELECT Id FROM Categories WHERE Name = 'Vitamins'");
        int supplier1 = GetId(connection, "SELECT TOP 1 Id FROM Suppliers ORDER BY Id");
        int supplier2 = GetId(connection, "SELECT TOP 1 Id FROM Suppliers ORDER BY Id DESC");

        DateTime in20Days = DateTime.Now.AddDays(20);   // expiring soon
        DateTime in2Years = DateTime.Now.AddYears(2);
        DateTime in1Year = DateTime.Now.AddYears(1);

        // Name, CategoryId, Dosage, Price, Stock, SupplierId, Expiry, RequiresPrescription, ReorderLevel
        (string, int, string, double, int, int, DateTime, int, int)[] medicines =
        {
            ("Paracetamol 500mg", painRelief, "500mg tablet", 5.00, 250, supplier1, in1Year, 0, 50),
            ("Ibuprofen 200mg",   painRelief, "200mg tablet", 8.50, 8,   supplier1, in20Days, 0, 20), // LOW STOCK + EXPIRING SOON
            ("Amoxicillin 250mg", antibiotics, "250mg capsule", 22.00, 120, supplier2, in1Year, 1, 30), // needs prescription
            ("Vitamin C 1000mg",  vitamins, "1000mg tablet", 12.75, 5, supplier2, in2Years, 0, 25),   // LOW STOCK
            ("Vitamin D3 2000IU", vitamins, "2000IU softgel", 18.00, 90, supplier1, in2Years, 0, 20)
        };

        using var command = connection.CreateCommand();
        command.CommandText = @"
INSERT INTO Medicines
  (Name, CategoryId, Dosage, Price, StockQuantity, SupplierId, ExpiryDate, RequiresPrescription, ReorderLevel)
VALUES
  (@name, @catId, @dosage, @price, @stock, @supId, @expiry, @rx, @reorder);";

        var pName = command.Parameters.Add("@name", SqlDbType.NVarChar, 200);
        var pCat = command.Parameters.Add("@catId", SqlDbType.Int);
        var pDose = command.Parameters.Add("@dosage", SqlDbType.NVarChar, 100);
        var pPrice = command.Parameters.Add("@price", SqlDbType.Float);
        var pStock = command.Parameters.Add("@stock", SqlDbType.Int);
        var pSup = command.Parameters.Add("@supId", SqlDbType.Int);
        var pExp = command.Parameters.Add("@expiry", SqlDbType.DateTime);
        var pRx = command.Parameters.Add("@rx", SqlDbType.Bit);
        var pReorder = command.Parameters.Add("@reorder", SqlDbType.Int);

        foreach (var (name, catId, dosage, price, stock, supId, expiry, rx, reorder) in medicines)
        {
            pName.Value = name;
            pCat.Value = catId;
            pDose.Value = dosage;
            pPrice.Value = price;
            pStock.Value = stock;
            pSup.Value = supId;
            pExp.Value = expiry;
            pRx.Value = rx;
            pReorder.Value = reorder;
            command.ExecuteNonQuery();
        }
    }

    /// <summary>Ensures the default system settings exist (without overwriting a changed value).</summary>
    private static void SeedSettings(SqlConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = @"
IF NOT EXISTS (SELECT 1 FROM Settings WHERE [Key] = 'ExpiryWarningDays')
INSERT INTO Settings ([Key], [Value]) VALUES ('ExpiryWarningDays', '30');";
        command.ExecuteNonQuery();
    }

    // ---------- small private helpers ----------

    private static long CountRows(SqlConnection connection, string table)
    {
        using var command = connection.CreateCommand();
        // Table name is a fixed literal from our own code (never user input), so this is safe.
        command.CommandText = $"SELECT COUNT(*) FROM {table};";
        return Convert.ToInt64(command.ExecuteScalar());
    }

    private static void InsertNamed(SqlConnection connection, string sql, params string[] values)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        var param = command.Parameters.Add("@v", SqlDbType.NVarChar, 200);
        foreach (var value in values)
        {
            param.Value = value;
            command.ExecuteNonQuery();
        }
    }

    private static int GetId(SqlConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return Convert.ToInt32(command.ExecuteScalar());
    }
}
