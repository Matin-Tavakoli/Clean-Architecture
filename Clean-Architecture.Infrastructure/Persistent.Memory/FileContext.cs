using Clean_Architecture.Domain.Orders.Entities;
using Clean_Architecture.Domain.Products.Entities;
using Clean_Architecture.Domain.Shared.ValueObjects;

namespace Clean_Architecture.Infrastructure.Persistent.Memory;

public class FileContext
{
    public List<Product> Products { get; set; }
    public List<Order> Orders { get; set; } = new List<Order>();



}