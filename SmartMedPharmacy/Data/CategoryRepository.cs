using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Data;

/// <summary>Reads and writes medicine categories (the Categories table).</summary>
public class CategoryRepository : RepositoryBase
{
    public Category Add(Category category)
    {
        return Run("creating the category", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Categories (Name) VALUES (@name); SELECT SCOPE_IDENTITY();";
            command.Parameters.AddWithValue("@name", category.Name);
            category.Id = Convert.ToInt32(command.ExecuteScalar());
            return category;
        });
    }

    public void Update(Category category)
    {
        Run("updating the category", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE Categories SET Name = @name WHERE Id = @id;";
            command.Parameters.AddWithValue("@name", category.Name);
            command.Parameters.AddWithValue("@id", category.Id);
            command.ExecuteNonQuery();
        });
    }

    public void Delete(int id)
    {
        Run("deleting the category", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Categories WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        });
    }

    public Category? GetById(int id)
    {
        return Run("loading the category", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name FROM Categories WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            return reader.Read()
                ? new Category { Id = GetInt(reader, "Id"), Name = GetString(reader, "Name") }
                : null;
        });
    }

    public List<Category> GetAll()
    {
        return Run("loading all categories", () =>
        {
            var list = new List<Category>();
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name FROM Categories ORDER BY Name;";
            using var reader = command.ExecuteReader();
            while (reader.Read())
                list.Add(new Category { Id = GetInt(reader, "Id"), Name = GetString(reader, "Name") });
            return list;
        });
    }
}
