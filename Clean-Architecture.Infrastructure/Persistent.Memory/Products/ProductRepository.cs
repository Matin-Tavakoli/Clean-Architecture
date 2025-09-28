using Clean_Architecture.Domain.Products.Entities;
using Clean_Architecture.Domain.Products.Repository;

namespace Clean_Architecture.Infrastructure.Persistent.Memory.Products;

public class ProductRepository : IProductRepository
{
    private readonly FileContext _fileContext;
    public ProductRepository(FileContext fileContext)
    {
        _fileContext = fileContext;
    }
    public void Add(Product product)
    {
        _fileContext.Products.Add(product);
    }

    public void Update(Product product)
    {
        var oldProduct = GetById(product.Id);
        Delete(oldProduct!);
        Add(product);
    }

    public Product? GetById(Guid id)
    {
        return _fileContext.Products.FirstOrDefault(p => p.Id == id);
    }

    public List<Product> GetAll()
    {
        return _fileContext.Products;
    }

    public void Delete(Product product)
    {
        _fileContext.Products.Remove(product);
    }

    public void SaveChanges()
    {
        // In a real database context, changes would be persisted here.
    }
}