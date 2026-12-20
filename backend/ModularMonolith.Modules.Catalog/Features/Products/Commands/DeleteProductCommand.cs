using MediatR;

namespace ModularMonolith.Modules.Catalog.Features.Products.Commands;

public record DeleteProductCommand(Guid Id) : IRequest<bool>;
