using Microsoft.Data.SqlClient;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Data;

/// <summary>
/// Reads and writes medicines (the Medicines table). When loading, it also LEFT JOINs to
/// Categories and Suppliers so each <see cref="Medicine"/> comes back with friendly
/// CategoryName / SupplierName text ready to show in a grid, not just raw ids.
/// </summary>
public class MedicineRepository : RepositoryBase
{
    // Shared SELECT used by GetAll/GetById so the column list stays identical in both.
    private const string SelectWithNames = @"
SELECT m.*, c.Name AS CategoryName, s.Name AS SupplierName
FROM Medicines m
LEFT JOIN Categories c ON c.Id = m.CategoryId
LEFT JOIN Suppliers s ON s.Id = m.SupplierId";

    public Medicine Add(Medicine medicine)
    {
        return Run("adding the medicine", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
INSERT INTO Medicines
  (Name, CategoryId, Dosage, Price, StockQuantity, SupplierId, ExpiryDate, RequiresPrescription, ReorderLevel)
VALUES
  (@name, @catId, @dosage, @price, @stock, @supId, @expiry, @rx, @reorder);
SELECT SCOPE_IDENTITY();";
            AddCommonParameters(command, medicine);
            medicine.Id = Convert.ToInt32(command.ExecuteScalar());
            return medicine;
        });
    }

    public void Update(Medicine medicine)
    {
        Run("updating the medicine", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
UPDATE Medicines
SET Name = @name, CategoryId = @catId, Dosage = @dosage, Price = @price,
    StockQuantity = @stock, SupplierId = @supId, ExpiryDate = @expiry,
    RequiresPrescription = @rx, ReorderLevel = @reorder
WHERE Id = @id;";
            AddCommonParameters(command, medicine);
            command.Parameters.AddWithValue("@id", medicine.Id);
            command.ExecuteNonQuery();
        });
    }

    public void Delete(int id)
    {
        Run("deleting the medicine", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Medicines WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        });
    }

    public Medicine? GetById(int id)
    {
        return Run("loading the medicine", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = SelectWithNames + " WHERE m.Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        });
    }

    public List<Medicine> GetAll()
    {
        return Run("loading all medicines", () =>
        {
            var list = new List<Medicine>();
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = SelectWithNames + " ORDER BY m.Name;";
            using var reader = command.ExecuteReader();
            while (reader.Read())
                list.Add(Map(reader));
            return list;
        });
    }

    /// <summary>
    /// Reduces a medicine's stock by <paramref name="quantity"/> in a single safe statement.
    /// Used when an order is placed (Phase 8).
    /// </summary>
    public void DecrementStock(int medicineId, int quantity)
    {
        Run("updating medicine stock", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText =
                "UPDATE Medicines SET StockQuantity = StockQuantity - @qty WHERE Id = @id;";
            command.Parameters.AddWithValue("@qty", quantity);
            command.Parameters.AddWithValue("@id", medicineId);
            command.ExecuteNonQuery();
        });
    }

    /// <summary>
    /// Increases a medicine's stock by <paramref name="quantity"/> in a single safe statement.
    /// Used by the Restock feature when a new delivery of stock arrives.
    /// </summary>
    public void IncreaseStock(int medicineId, int quantity)
    {
        Run("restocking the medicine", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText =
                "UPDATE Medicines SET StockQuantity = StockQuantity + @qty WHERE Id = @id;";
            command.Parameters.AddWithValue("@qty", quantity);
            command.Parameters.AddWithValue("@id", medicineId);
            command.ExecuteNonQuery();
        });
    }

    // ---------- private helpers ----------

    private static void AddCommonParameters(SqlCommand command, Medicine m)
    {
        command.Parameters.AddWithValue("@name", m.Name);
        command.Parameters.AddWithValue("@catId", m.CategoryId);
        command.Parameters.AddWithValue("@dosage", (object?)m.Dosage ?? DBNull.Value);
        command.Parameters.AddWithValue("@price", (double)m.Price);
        command.Parameters.AddWithValue("@stock", m.StockQuantity);
        command.Parameters.AddWithValue("@supId", m.SupplierId);
        command.Parameters.AddWithValue("@expiry",
            m.ExpiryDate.HasValue ? (object)FormatDateOnly(m.ExpiryDate.Value) : DBNull.Value);
        command.Parameters.AddWithValue("@rx", m.RequiresPrescription ? 1 : 0);
        command.Parameters.AddWithValue("@reorder", m.ReorderLevel);
    }

    private static Medicine Map(SqlDataReader r) => new()
    {
        Id = GetInt(r, "Id"),
        Name = GetString(r, "Name"),
        CategoryId = GetInt(r, "CategoryId"),
        Dosage = GetNullableString(r, "Dosage"),
        Price = GetDecimal(r, "Price"),
        StockQuantity = GetInt(r, "StockQuantity"),
        SupplierId = GetInt(r, "SupplierId"),
        ExpiryDate = GetNullableDateTime(r, "ExpiryDate"),
        RequiresPrescription = GetBool(r, "RequiresPrescription"),
        ReorderLevel = GetInt(r, "ReorderLevel"),
        CategoryName = GetNullableString(r, "CategoryName"),
        SupplierName = GetNullableString(r, "SupplierName")
    };
}
