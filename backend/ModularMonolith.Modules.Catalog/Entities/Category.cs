using ModularMonolith.SharedKernel.Entities;

namespace ModularMonolith.Modules.Catalog.Entities;

public class Category : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public ICollection<Product> Products { get; private set; } = new List<Product>();

    private Category() { }

    public static Category Create(string name, string? description = null)
    {
        return new Category
        {
            Name = name,
            Description = description
        };
    }

    public void Update(string name, string? description)
    {
        Name = name;
        Description = description;
        MarkUpdated();
    }
}
