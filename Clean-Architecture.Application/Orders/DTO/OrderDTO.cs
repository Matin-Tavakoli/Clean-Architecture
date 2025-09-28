namespace Clean_Architecture.Application.Orders.DTO;

public class OrderDTO
{
    public Guid Id { get;  set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}
public class AddOrderDTO
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

public class EditOrderDTO
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

public class FinallyOrderDTO
{
    public Guid Id { get; set; }
    
}
