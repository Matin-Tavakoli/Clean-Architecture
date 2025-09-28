using Clean_Architecture.Domain.Orders.Entities;

namespace Clean_Architecture.Domain.Orders.Repository;

public interface IOrderRepository
{
    void Add(Order order);
    void Update(Order order);
    Order? GetById(Guid id);
    List<Order> GetAll();
    void SaveChanges();
}