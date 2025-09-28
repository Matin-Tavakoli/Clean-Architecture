using Clean_Architecture.Domain.Shared.ValueObjects;

namespace Clean_Architecture.Application.Products.DTO;

public class ProductDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Money Price { get; set; }
}
public class AddProductDTO
{
    public string Name { get; set; }
    public Money Price { get; set; }
}
public class EditProductDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Money Price { get; set; }
}