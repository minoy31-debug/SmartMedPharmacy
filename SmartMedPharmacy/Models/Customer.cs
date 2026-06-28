namespace SmartMedPharmacy.Models;

/// <summary>
/// A customer — a person who buys medicines. Inherits everything from <see cref="Person"/>
/// (name, email, password, etc.) and adds the one thing only customers need: a delivery
/// <see cref="Address"/>.
///
/// The action methods below (PlaceOrder, etc.) are declared here to model what a customer
/// is responsible for. The real database/cart logic is carried out by the service and
/// repository layers built in later phases — these are kept as documented placeholders so
/// the class clearly expresses the role's behaviour.
/// </summary>
public class Customer : Person
{
    /// <summary>The customer's delivery / contact address.</summary>
    public string? Address { get; set; }

    /// <summary>Returns this role's name. See <see cref="Person.GetRoleName"/>.</summary>
    public override string GetRoleName() => "Customer";

    /// <summary>Places a new order. Implemented via OrderService in Phase 8.</summary>
    public void PlaceOrder(Order order) =>
        throw new NotImplementedException("Order placement is handled by OrderService (Phase 8).");

    /// <summary>Returns this customer's past orders. Implemented via OrderRepository in Phase 9.</summary>
    public List<Order> GetOrderHistory() =>
        throw new NotImplementedException("Order history is handled by OrderRepository (Phase 9).");

    /// <summary>Updates editable profile fields. Implemented via UserRepository in Phase 9.</summary>
    public void UpdateProfile(string fullName, string? phone, string? address) =>
        throw new NotImplementedException("Profile updates are handled by UserRepository (Phase 9).");
}
