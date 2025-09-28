using Clean_Architecture.Domain.Orders.Entities;
using Clean_Architecture.Domain.Orders.Repository;

namespace Clean_Architecture.Infrastructure.Persistent.Memory.Orders;

public class OrderRepository : IOrderRepository
{
    private readonly FileContext _fileContext;
    public OrderRepository(FileContext fileContext)
    {
        _fileContext = fileContext;
    }
    public void Add(Order order)
    {
        _fileContext.Orders.Add(order);
    }

    public void Update(Order order)
    {
        var oldOrder = GetById(order.Id);
        _fileContext.Orders.Remove(oldOrder!);
        Add(order);
    }

    public Order? GetById(Guid id)
    {
        return _fileContext.Orders.FirstOrDefault(o => o.Id == id);
    }

    public List<Order> GetAll()
    {
        return _fileContext.Orders;
    }

    public void SaveChanges()
    {
        // In a real database context, changes would be persisted here.
    }
}