using ModularMonolith.SharedKernel.Entities;

namespace ModularMonolith.Modules.Catalog.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public string? ImageUrl { get; private set; }
    public int StockQuantity { get; private set; }
    public Guid CategoryId { get; private set; }
    public Category? Category { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Product() { }

    public static Product Create(string name, decimal price, Guid categoryId, string? description = null, string? imageUrl = null, int stockQuantity = 0)
    {
        return new Product
        {
            Name = name,
            Description = description,
            Price = price,
            ImageUrl = imageUrl,
            StockQuantity = stockQuantity,
            CategoryId = categoryId
        };
    }

    public void UpdateDetails(string name, decimal price, string? description, string? imageUrl)
    {
        Name = name;
        Price = price;
        Description = description;
        ImageUrl = imageUrl;
        MarkUpdated();
    }

    public void UpdateStock(int quantity)
    {
        StockQuantity = quantity;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }
}
