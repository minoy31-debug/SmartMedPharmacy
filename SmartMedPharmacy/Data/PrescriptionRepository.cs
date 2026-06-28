using Microsoft.Data.SqlClient;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Data;

/// <summary>Reads and writes prescription uploads (the Prescriptions table).</summary>
public class PrescriptionRepository : RepositoryBase
{
    public Prescription Add(Prescription prescription)
    {
        return Run("saving the prescription", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
INSERT INTO Prescriptions (CustomerId, OrderItemId, FilePath, UploadedDate, Status, VerifiedByAdminId)
VALUES (@custId, @itemId, @path, @uploaded, @status, @adminId);
SELECT SCOPE_IDENTITY();";
            AddCommonParameters(command, prescription);
            prescription.Id = Convert.ToInt32(command.ExecuteScalar());
            return prescription;
        });
    }

    public void Update(Prescription prescription)
    {
        Run("updating the prescription", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
UPDATE Prescriptions
SET CustomerId = @custId, OrderItemId = @itemId, FilePath = @path,
    UploadedDate = @uploaded, Status = @status, VerifiedByAdminId = @adminId
WHERE Id = @id;";
            AddCommonParameters(command, prescription);
            command.Parameters.AddWithValue("@id", prescription.Id);
            command.ExecuteNonQuery();
        });
    }

    public void Delete(int id)
    {
        Run("deleting the prescription", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Prescriptions WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        });
    }

    public Prescription? GetById(int id)
    {
        return Run("loading the prescription", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Prescriptions WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        });
    }

    public List<Prescription> GetAll()
    {
        return Run("loading all prescriptions", () =>
        {
            var list = new List<Prescription>();
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Prescriptions ORDER BY UploadedDate DESC;";
            using var reader = command.ExecuteReader();
            while (reader.Read())
                list.Add(Map(reader));
            return list;
        });
    }

    private static void AddCommonParameters(SqlCommand command, Prescription p)
    {
        command.Parameters.AddWithValue("@custId", p.CustomerId);
        command.Parameters.AddWithValue("@itemId", (object?)p.OrderItemId ?? DBNull.Value);
        command.Parameters.AddWithValue("@path", p.FilePath);
        command.Parameters.AddWithValue("@uploaded", FormatDate(p.UploadedDate));
        command.Parameters.AddWithValue("@status", p.Status.ToString());
        command.Parameters.AddWithValue("@adminId", (object?)p.VerifiedByAdminId ?? DBNull.Value);
    }

    private static Prescription Map(SqlDataReader r) => new()
    {
        Id = GetInt(r, "Id"),
        CustomerId = GetInt(r, "CustomerId"),
        OrderItemId = GetNullableInt(r, "OrderItemId"),
        FilePath = GetString(r, "FilePath"),
        UploadedDate = GetDateTime(r, "UploadedDate"),
        Status = Enum.TryParse<PrescriptionStatus>(GetString(r, "Status"), out var s) ? s : PrescriptionStatus.Pending,
        VerifiedByAdminId = GetNullableInt(r, "VerifiedByAdminId")
    };
}
