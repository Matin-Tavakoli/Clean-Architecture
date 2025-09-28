using Clean_Architecture.Domain.Products.Entities;

namespace Clean_Architecture.Domain.Products.Repository;

public interface IProductRepository
{
    void Add(Product product);
    void Update(Product product);
    Product? GetById(Guid id);
    List<Product> GetAll();
    void Delete(Product product);
    void SaveChanges();
}