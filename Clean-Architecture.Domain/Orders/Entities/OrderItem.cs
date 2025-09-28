namespace Clean_Architecture.Domain.Orders.Entities;

using Clean_Architecture.Domain.Shared.ValueObjects;

public class OrderItem
{
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }


    public Money LineTotal => UnitPrice * Quantity;

    private OrderItem() { } 
    public OrderItem(Guid productId, int quantity, Money unitPrice)
    {
        if (productId == Guid.Empty) throw new ArgumentException("Product ID cannot be empty.");
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
        if (unitPrice is null) throw new ArgumentNullException(nameof(unitPrice));
        if (unitPrice.Amount <= 0) throw new ArgumentException("Unit price must be positive.");

        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    internal void IncreaseQuantity(int by)
    {
        if (by <= 0) throw new ArgumentException("Increase must be positive.");
        Quantity += by;
    }

    internal void SetQuantity(int newQuantity)
    {
        if (newQuantity <= 0) throw new ArgumentException("Quantity must be positive.");
        Quantity = newQuantity;
    }

    internal void ChangeUnitPrice(Money newPrice)
    {
        if (newPrice is null) throw new ArgumentNullException(nameof(newPrice));
        if (newPrice.Amount <= 0) throw new ArgumentException("Unit price must be positive.");
        UnitPrice = newPrice;
    }
}
