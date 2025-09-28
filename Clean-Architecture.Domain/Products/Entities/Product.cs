using Clean_Architecture.Domain.Shared.ValueObjects;

namespace Clean_Architecture.Domain.Products.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Money Price { get; private set; }
    public readonly List<ProductImage> _productImages = new();

    public Product(string name, Money price)
    {
        Guard(name);
        Name = name;
        Price = price;
        Id = Guid.NewGuid();
    }

    public void Edit(string name, Money price)
    {
        Guard(name);
        Name = name;
        Price = price;
    }
    public void AddImage(string imageUrl , bool isMain)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            throw new ArgumentException("Image URL cannot be empty.");
        ProductImage image = new ProductImage(imageUrl, false);
        if (isMain)
        {
            foreach (var img in _productImages)
            {
                img.RemoveAsMainImage();
            }
            image.SetAsMainImage();
        }

        _productImages.Add(image);
    }
    public void RemoveImage(Guid imageId)
    {
        var image = _productImages.FirstOrDefault(img => img.Id == imageId);
        if (image == null)
            throw new ArgumentException("Image not found.");
        _productImages.Remove(image);
    }

    private void Guard(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name cannot be empty.");
        
    }
}