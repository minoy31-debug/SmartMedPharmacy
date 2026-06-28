using Microsoft.Data.SqlClient;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Data;

/// <summary>Reads and writes suppliers (the Suppliers table).</summary>
public class SupplierRepository : RepositoryBase
{
    public Supplier Add(Supplier supplier)
    {
        return Run("creating the supplier", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText =
                "INSERT INTO Suppliers (Name, ContactInfo) VALUES (@name, @contact); SELECT SCOPE_IDENTITY();";
            command.Parameters.AddWithValue("@name", supplier.Name);
            command.Parameters.AddWithValue("@contact", (object?)supplier.ContactInfo ?? DBNull.Value);
            supplier.Id = Convert.ToInt32(command.ExecuteScalar());
            return supplier;
        });
    }

    public void Update(Supplier supplier)
    {
        Run("updating the supplier", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE Suppliers SET Name = @name, ContactInfo = @contact WHERE Id = @id;";
            command.Parameters.AddWithValue("@name", supplier.Name);
            command.Parameters.AddWithValue("@contact", (object?)supplier.ContactInfo ?? DBNull.Value);
            command.Parameters.AddWithValue("@id", supplier.Id);
            command.ExecuteNonQuery();
        });
    }

    public void Delete(int id)
    {
        Run("deleting the supplier", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Suppliers WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        });
    }

    public Supplier? GetById(int id)
    {
        return Run("loading the supplier", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, ContactInfo FROM Suppliers WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        });
    }

    public List<Supplier> GetAll()
    {
        return Run("loading all suppliers", () =>
        {
            var list = new List<Supplier>();
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, ContactInfo FROM Suppliers ORDER BY Name;";
            using var reader = command.ExecuteReader();
            while (reader.Read())
                list.Add(Map(reader));
            return list;
        });
    }

    private static Supplier Map(SqlDataReader r) => new()
    {
        Id = GetInt(r, "Id"),
        Name = GetString(r, "Name"),
        ContactInfo = GetNullableString(r, "ContactInfo")
    };
}
