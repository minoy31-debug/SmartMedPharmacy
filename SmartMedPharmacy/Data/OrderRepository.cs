using Microsoft.Data.SqlClient;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Data;

/// <summary>
/// Reads and writes orders. An order spans two tables â€” Orders (the header) and OrderItems
/// (the lines) â€” so this repository always keeps them together: when you add an order it saves
/// the header and every line inside one transaction (all-or-nothing), and when you load an
/// order it fills in its <see cref="Order.Items"/> list as well.
/// </summary>
public class OrderRepository : RepositoryBase
{
    /// <summary>
    /// Saves a new order and all of its line items as a single transaction. If anything fails
    /// part-way, the whole thing is rolled back so we never store a half-saved order.
    /// </summary>
    public Order Add(Order order)
    {
        return Run("placing the order", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var transaction = connection.BeginTransaction();

            // 1. Insert the order header.
            using (var headerCmd = connection.CreateCommand())
            {
                headerCmd.Transaction = transaction;
                headerCmd.CommandText = @"
INSERT INTO Orders (CustomerId, OrderDate, Status, TotalAmount, PrescriptionFilePath)
VALUES (@custId, @date, @status, @total, @rxPath);
SELECT SCOPE_IDENTITY();";
                headerCmd.Parameters.AddWithValue("@custId", order.CustomerId);
                headerCmd.Parameters.AddWithValue("@date", FormatDate(order.OrderDate));
                headerCmd.Parameters.AddWithValue("@status", order.Status.ToString());
                headerCmd.Parameters.AddWithValue("@total", (double)order.TotalAmount);
                headerCmd.Parameters.AddWithValue("@rxPath",
                    (object?)order.PrescriptionFilePath ?? DBNull.Value);
                order.Id = Convert.ToInt32(headerCmd.ExecuteScalar());
            }

            // 2. Insert each line, pointing at the new order id.
            foreach (var item in order.Items)
            {
                item.OrderId = order.Id;
                using var itemCmd = connection.CreateCommand();
                itemCmd.Transaction = transaction;
                itemCmd.CommandText = @"
INSERT INTO OrderItems (OrderId, MedicineId, MedicineNameSnapshot, Quantity, UnitPrice, Subtotal)
VALUES (@orderId, @medId, @snapshot, @qty, @unit, @subtotal);
SELECT SCOPE_IDENTITY();";
                itemCmd.Parameters.AddWithValue("@orderId", item.OrderId);
                itemCmd.Parameters.AddWithValue("@medId", item.MedicineId);
                itemCmd.Parameters.AddWithValue("@snapshot", item.MedicineNameSnapshot);
                itemCmd.Parameters.AddWithValue("@qty", item.Quantity);
                itemCmd.Parameters.AddWithValue("@unit", (double)item.UnitPrice);
                itemCmd.Parameters.AddWithValue("@subtotal", (double)item.CalculateSubtotal());
                // Capture the new line's id so it can be linked (e.g. by a prescription record).
                item.Id = Convert.ToInt32(itemCmd.ExecuteScalar());
            }

            transaction.Commit();
            return order;
        });
    }

    /// <summary>Updates an order header (status and total). Line items are not changed here.</summary>
    public void Update(Order order)
    {
        Run("updating the order", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = @"
UPDATE Orders
SET Status = @status, TotalAmount = @total, PrescriptionFilePath = @rxPath
WHERE Id = @id;";
            command.Parameters.AddWithValue("@status", order.Status.ToString());
            command.Parameters.AddWithValue("@total", (double)order.TotalAmount);
            command.Parameters.AddWithValue("@rxPath", (object?)order.PrescriptionFilePath ?? DBNull.Value);
            command.Parameters.AddWithValue("@id", order.Id);
            command.ExecuteNonQuery();
        });
    }

    /// <summary>Convenience method to change just the status of an order.</summary>
    public void UpdateStatus(int orderId, OrderStatus status)
    {
        Run("updating the order status", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE Orders SET Status = @status WHERE Id = @id;";
            command.Parameters.AddWithValue("@status", status.ToString());
            command.Parameters.AddWithValue("@id", orderId);
            command.ExecuteNonQuery();
        });
    }

    /// <summary>Deletes an order and its line items (lines first to respect the reference).</summary>
    public void Delete(int id)
    {
        Run("deleting the order", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            using var transaction = connection.BeginTransaction();

            using (var itemsCmd = connection.CreateCommand())
            {
                itemsCmd.Transaction = transaction;
                itemsCmd.CommandText = "DELETE FROM OrderItems WHERE OrderId = @id;";
                itemsCmd.Parameters.AddWithValue("@id", id);
                itemsCmd.ExecuteNonQuery();
            }
            using (var orderCmd = connection.CreateCommand())
            {
                orderCmd.Transaction = transaction;
                orderCmd.CommandText = "DELETE FROM Orders WHERE Id = @id;";
                orderCmd.Parameters.AddWithValue("@id", id);
                orderCmd.ExecuteNonQuery();
            }

            transaction.Commit();
        });
    }

    public Order? GetById(int id)
    {
        return Run("loading the order", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            Order? order = LoadHeader(connection, "WHERE o.Id = @id", ("@id", id)).FirstOrDefault();
            if (order is not null)
                order.Items = LoadItems(connection, order.Id);
            return order;
        });
    }

    public List<Order> GetAll()
    {
        return Run("loading all orders", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            var orders = LoadHeader(connection, "ORDER BY o.OrderDate DESC");
            foreach (var order in orders)
                order.Items = LoadItems(connection, order.Id);
            return orders;
        });
    }

    /// <summary>Returns only the orders belonging to one customer (newest first).</summary>
    public List<Order> GetByCustomer(int customerId)
    {
        return Run("loading the customer's orders", () =>
        {
            using var connection = DbConnectionFactory.CreateOpenConnection();
            var orders = LoadHeader(connection,
                "WHERE o.CustomerId = @custId ORDER BY o.OrderDate DESC", ("@custId", customerId));
            foreach (var order in orders)
                order.Items = LoadItems(connection, order.Id);
            return orders;
        });
    }

    // ---------- private helpers ----------

    /// <summary>Loads order headers (with the customer's name) matching an optional WHERE clause.</summary>
    private static List<Order> LoadHeader(SqlConnection connection, string whereOrOrderBy,
        params (string Name, object Value)[] parameters)
    {
        var orders = new List<Order>();
        using var command = connection.CreateCommand();
        command.CommandText = @"
SELECT o.*, u.FullName AS CustomerName
FROM Orders o
LEFT JOIN Users u ON u.Id = o.CustomerId
" + whereOrOrderBy + ";";
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            orders.Add(new Order
            {
                Id = GetInt(reader, "Id"),
                CustomerId = GetInt(reader, "CustomerId"),
                OrderDate = GetDateTime(reader, "OrderDate"),
                Status = ParseStatus(GetString(reader, "Status")),
                TotalAmount = GetDecimal(reader, "TotalAmount"),
                PrescriptionFilePath = GetNullableString(reader, "PrescriptionFilePath"),
                CustomerName = GetNullableString(reader, "CustomerName")
            });
        }
        return orders;
    }

    /// <summary>Loads all line items for one order.</summary>
    private static List<OrderItem> LoadItems(SqlConnection connection, int orderId)
    {
        var items = new List<OrderItem>();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM OrderItems WHERE OrderId = @orderId ORDER BY Id;";
        command.Parameters.AddWithValue("@orderId", orderId);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new OrderItem
            {
                Id = GetInt(reader, "Id"),
                OrderId = GetInt(reader, "OrderId"),
                MedicineId = GetInt(reader, "MedicineId"),
                MedicineNameSnapshot = GetString(reader, "MedicineNameSnapshot"),
                Quantity = GetInt(reader, "Quantity"),
                UnitPrice = GetDecimal(reader, "UnitPrice"),
                Subtotal = GetDecimal(reader, "Subtotal")
            });
        }
        return items;
    }

    /// <summary>Turns the stored status text back into the OrderStatus enum (defaults to Pending).</summary>
    private static OrderStatus ParseStatus(string text) =>
        Enum.TryParse<OrderStatus>(text, out var status) ? status : OrderStatus.Pending;
}
