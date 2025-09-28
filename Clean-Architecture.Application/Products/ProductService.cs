using Clean_Architecture.Application.Products.DTO;
using Clean_Architecture.Domain.Products;
using Clean_Architecture.Domain.Products.Entities;
using Clean_Architecture.Domain.Products.Repository;

namespace Clean_Architecture.Application.Products;

public interface IProductService
{
    void AddProduct(AddProductDTO addProductDto);
    void EditProduct(EditProductDTO editProductDto);
    void DeleteProduct(Guid id);
    List<ProductDTO> GetAllProducts();
    ProductDTO? GetProductById(Guid id);

}

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    public void AddProduct(AddProductDTO addProductDto)
    {
        var product = new Product(addProductDto.Name, addProductDto.Price);
        _productRepository.Add(product);
    }

    public void EditProduct(EditProductDTO editProductDto)
    {
        var product = _productRepository.GetById(editProductDto.Id);
        if (product == null)
            throw new Exception("Product not found");
        product.Edit(editProductDto.Name, editProductDto.Price);
        _productRepository.Update(product);
        _productRepository.SaveChanges();
    }

    public void DeleteProduct(Guid id)
    {
        var product = _productRepository.GetById(id);
        if (product == null)
            throw new Exception("Product not found");
        _productRepository.Delete(product);
        _productRepository.SaveChanges();
    }

    public List<ProductDTO> GetAllProducts()
    {
        var products = _productRepository.GetAll();
        return products.Select(p => new ProductDTO
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price
        }).ToList();
    }

    public ProductDTO? GetProductById(Guid id)
    {
        var product = _productRepository.GetById(id);
        if (product == null)
            return null;
        return new ProductDTO
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        };
    }
}