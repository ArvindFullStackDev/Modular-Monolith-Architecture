using MediatR;
using ModularMonolith.Modules.Catalog.Contracts;

namespace ModularMonolith.Modules.Catalog.Features.Products.Queries;

public record GetAllProductsQuery : IRequest<IReadOnlyList<ProductDto>>;
