namespace Clean_Architecture.Domain.Products.Entities;

public class ProductImage
{
    public Guid Id { get; private set; }
    public string Url { get; private set; }
    public bool? IsMain { get; private set; } = false;

    public ProductImage(string url , bool? isMain)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new Exception("Image can not be null");
        }
        Id = Guid.NewGuid();
        Url = url;
        IsMain = isMain;
    }

    public void SetAsMainImage()
    {
        IsMain = true;
    }
    public void RemoveAsMainImage()
    {
        IsMain = false;
    }
}