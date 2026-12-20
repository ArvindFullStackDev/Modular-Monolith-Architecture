using MediatR;
using ModularMonolith.Modules.Catalog.Contracts;

namespace ModularMonolith.Modules.Catalog.Features.Products.Commands;

public record CreateProductCommand(string Name, string? Description, decimal Price, string? ImageUrl, int StockQuantity, Guid CategoryId)
    : IRequest<ProductDto>;
