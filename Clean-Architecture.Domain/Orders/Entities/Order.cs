namespace Clean_Architecture.Domain.Orders.Entities;

using Clean_Architecture.Domain.Shared.ValueObjects;
using System.Linq;

public class Order
{
    private readonly List<OrderItem> _items = new(); 
    public Guid Id { get; private set; }

    public bool IsFinalized { get; private set; }
    public DateTime? FinalizedAt { get; private set; }


    private Order() { } 
    public Order(Guid? id = null)
    {
        Id = id is { } v && v != Guid.Empty ? v : Guid.NewGuid();
    }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();


    public int TotalItems => _items.Sum(i => i.Quantity);
    public Money TotalPrice => _items.Aggregate(Money.Zero(_items[0].UnitPrice.Currency), (acc, i) => acc + i.LineTotal);

    public void AddItem(Guid productId, int quantity, Money unitPrice)
    {
        EnsureNotFinalized();
        Guard(productId, quantity, unitPrice);

        var existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is null)
        {
            _items.Add(new OrderItem(productId, quantity, unitPrice));
        }
        else
        {
            existing.IncreaseQuantity(quantity);
            existing.ChangeUnitPrice(unitPrice);
        }
    }

    public void ChangeItemQuantity(Guid productId, int newQuantity)
    {
        EnsureNotFinalized();
        if (newQuantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");

        var item = FindItem(productId);
        item.SetQuantity(newQuantity);
    }

    public void RemoveItem(Guid productId)
    {
        EnsureNotFinalized();
        var item = FindItem(productId);
        _items.Remove(item);
    }

    public void FinalizeOrder()
    {
        if (IsFinalized) throw new InvalidOperationException("Order is already finalized.");
        if (_items.Count == 0) throw new InvalidOperationException("Cannot finalize empty order.");
        IsFinalized = true;
        FinalizedAt = DateTime.UtcNow;
    }

    private OrderItem FindItem(Guid productId)
    {
        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null) throw new InvalidOperationException("Item not found in order.");
        return item;
    }

    private static void Guard(Guid productId, int quantity, Money unitPrice)
    {
        if (productId == Guid.Empty) throw new ArgumentException("Product ID cannot be empty.");
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
        if (unitPrice is null) throw new ArgumentNullException(nameof(unitPrice));
        if (unitPrice.Amount <= 0) throw new ArgumentException("Unit price must be positive.");
    }

    private void EnsureNotFinalized()
    {
        if (IsFinalized) throw new InvalidOperationException("Finalized order cannot be changed.");
    }
}
