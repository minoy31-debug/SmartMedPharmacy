using Microsoft.Data.SqlClient;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Data;

/// <summary>Reads and writes promotions (the Promotions table).</summary>
public class PromotionRepository : RepositoryBase
{
    public Promotion Add(Promotion promo)
    {
        return Run("creating the promotion", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
INSERT INTO Promotions (MedicineId, CategoryId, DiscountPercent, StartDate, EndDate, IsActive)
VALUES (@medId, @catId, @discount, @start, @end, @active);
SELECT SCOPE_IDENTITY();";
            AddCommonParameters(command, promo);
            promo.Id = Convert.ToInt32(command.ExecuteScalar());
            return promo;
        });
    }

    public void Update(Promotion promo)
    {
        Run("updating the promotion", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
UPDATE Promotions
SET MedicineId = @medId, CategoryId = @catId, DiscountPercent = @discount,
    StartDate = @start, EndDate = @end, IsActive = @active
WHERE Id = @id;";
            AddCommonParameters(command, promo);
            command.Parameters.AddWithValue("@id", promo.Id);
            command.ExecuteNonQuery();
        });
    }

    public void Delete(int id)
    {
        Run("deleting the promotion", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Promotions WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        });
    }

    public Promotion? GetById(int id)
    {
        return Run("loading the promotion", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Promotions WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        });
    }

    public List<Promotion> GetAll()
    {
        return Run("loading all promotions", () =>
        {
            var list = new List<Promotion>();
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Promotions ORDER BY StartDate DESC;";
            using var reader = command.ExecuteReader();
            while (reader.Read())
                list.Add(Map(reader));
            return list;
        });
    }

    private static void AddCommonParameters(SqlCommand command, Promotion p)
    {
        command.Parameters.AddWithValue("@medId", (object?)p.MedicineId ?? DBNull.Value);
        command.Parameters.AddWithValue("@catId", (object?)p.CategoryId ?? DBNull.Value);
        command.Parameters.AddWithValue("@discount", p.DiscountPercent);
        command.Parameters.AddWithValue("@start", FormatDateOnly(p.StartDate));
        command.Parameters.AddWithValue("@end", FormatDateOnly(p.EndDate));
        command.Parameters.AddWithValue("@active", p.IsActive ? 1 : 0);
    }

    private static Promotion Map(SqlDataReader r) => new()
    {
        Id = GetInt(r, "Id"),
        MedicineId = GetNullableInt(r, "MedicineId"),
        CategoryId = GetNullableInt(r, "CategoryId"),
        DiscountPercent = GetDouble(r, "DiscountPercent"),
        StartDate = GetDateTime(r, "StartDate"),
        EndDate = GetDateTime(r, "EndDate"),
        IsActive = GetBool(r, "IsActive")
    };
}
