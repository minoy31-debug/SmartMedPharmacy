using Microsoft.Data.SqlClient;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Data;

/// <summary>
/// Reads and writes user accounts in the Users table. All three roles (SuperAdmin, Admin,
/// Customer) live in this one table and are told apart by the Role column. When loading a row
/// this repository creates the correct .NET type (Customer / Admin / SuperAdmin) based on Role,
/// so the rest of the app gets a properly-typed object back.
/// </summary>
public class UserRepository : RepositoryBase
{
    /// <summary>Inserts a new user and returns the same object with its new database Id filled in.</summary>
    public Person Add(Person user)
    {
        return Run("creating the user account", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
INSERT INTO Users (Role, FullName, Email, Phone, PasswordHash, Address, EmployeeId, IsActive, CreatedDate)
VALUES (@role, @name, @email, @phone, @hash, @address, @empId, @active, @created);
SELECT SCOPE_IDENTITY();";
            AddCommonParameters(command, user);
            user.Id = Convert.ToInt32(command.ExecuteScalar());
            return user;
        });
    }

    /// <summary>Updates an existing user's editable fields (not the role).</summary>
    public void Update(Person user)
    {
        Run("updating the user account", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
UPDATE Users
SET FullName = @name, Email = @email, Phone = @phone, PasswordHash = @hash,
    Address = @address, EmployeeId = @empId, IsActive = @active
WHERE Id = @id;";
            AddCommonParameters(command, user);
            command.Parameters.AddWithValue("@id", user.Id);
            command.ExecuteNonQuery();
        });
    }

    /// <summary>Permanently deletes a user by id. (Admins are usually deactivated, not deleted.)</summary>
    public void Delete(int id)
    {
        Run("deleting the user account", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Users WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        });
    }

    /// <summary>Returns one user by id, or null if not found.</summary>
    public Person? GetById(int id)
    {
        return Run("loading the user account", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Users WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapPerson(reader) : null;
        });
    }

    /// <summary>Returns one user by email (used for login and duplicate checks), or null.</summary>
    public Person? GetByEmail(string email)
    {
        return Run("looking up the user by email", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Users WHERE Email = @email;";
            command.Parameters.AddWithValue("@email", email);
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapPerson(reader) : null;
        });
    }

    /// <summary>True if an account already exists with this email (case-insensitive).</summary>
    public bool EmailExists(string email) => GetByEmail(email) is not null;

    /// <summary>Returns every user of every role.</summary>
    public List<Person> GetAll()
    {
        return Run("loading all users", () =>
        {
            var people = new List<Person>();
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Users ORDER BY FullName;";
            using var reader = command.ExecuteReader();
            while (reader.Read())
                people.Add(MapPerson(reader));
            return people;
        });
    }

    /// <summary>Returns only Customer accounts.</summary>
    public List<Customer> GetAllCustomers() =>
        GetAll().OfType<Customer>().ToList();

    /// <summary>Returns Admin and SuperAdmin accounts (i.e. all staff).</summary>
    public List<Person> GetAllStaff() =>
        GetAll().Where(p => p is Admin).ToList();

    // ---------- private mapping helpers ----------

    /// <summary>Adds the parameters shared by INSERT and UPDATE, reading role-specific fields safely.</summary>
    private static void AddCommonParameters(SqlCommand command, Person user)
    {
        // Address only exists on customers; EmployeeId only on staff. Use the right one per type.
        string? address = (user as Customer)?.Address;
        string? employeeId = (user as StaffMember)?.EmployeeId;

        command.Parameters.AddWithValue("@role", user.GetRoleName());
        command.Parameters.AddWithValue("@name", user.FullName);
        command.Parameters.AddWithValue("@email", user.Email);
        command.Parameters.AddWithValue("@phone", (object?)user.Phone ?? DBNull.Value);
        command.Parameters.AddWithValue("@hash", user.PasswordHash);
        command.Parameters.AddWithValue("@address", (object?)address ?? DBNull.Value);
        command.Parameters.AddWithValue("@empId", (object?)employeeId ?? DBNull.Value);
        command.Parameters.AddWithValue("@active", user.IsActive ? 1 : 0);
        command.Parameters.AddWithValue("@created", FormatDate(user.CreatedDate));
    }

    /// <summary>Builds the correct Person subclass from a database row, based on the Role column.</summary>
    private static Person MapPerson(SqlDataReader r)
    {
        string role = GetString(r, "Role");

        // Choose the concrete type first, then fill the shared fields.
        Person person = role switch
        {
            "SuperAdmin" => new SuperAdmin(),
            "Admin" => new Admin(),
            _ => new Customer()
        };

        person.Id = GetInt(r, "Id");
        person.FullName = GetString(r, "FullName");
        person.Email = GetString(r, "Email");
        person.Phone = GetNullableString(r, "Phone");
        person.PasswordHash = GetString(r, "PasswordHash");
        person.IsActive = GetBool(r, "IsActive");
        person.CreatedDate = GetDateTime(r, "CreatedDate");

        // Fill the role-specific fields.
        if (person is Customer customer)
            customer.Address = GetNullableString(r, "Address");
        if (person is StaffMember staff)
            staff.EmployeeId = GetNullableString(r, "EmployeeId");

        return person;
    }
}
