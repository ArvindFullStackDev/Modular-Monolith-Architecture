using MediatR;

namespace ModularMonolith.Modules.Catalog.Features.Products.Commands;

public record UpdateProductCommand(Guid Id, string Name, string? Description, decimal Price, string? ImageUrl) : IRequest<bool>;
