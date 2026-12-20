namespace ModularMonolith.Modules.Catalog.Contracts;

public record ProductDto(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    string? ImageUrl,
    int StockQuantity,
    Guid CategoryId,
    string? CategoryName,
    DateTime CreatedAt);

public record CreateProductRequest(string Name, string? Description, decimal Price, string? ImageUrl, int StockQuantity, Guid CategoryId);
public record UpdateProductRequest(string Name, string? Description, decimal Price, string? ImageUrl);
public record CategoryDto(Guid Id, string Name, string? Description, DateTime CreatedAt);
public record CreateCategoryRequest(string Name, string? Description);
