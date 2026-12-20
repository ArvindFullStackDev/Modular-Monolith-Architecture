using Mapster;
using MediatR;
using ModularMonolith.Modules.Catalog.Contracts;
using ModularMonolith.Modules.Catalog.Repositories;

namespace ModularMonolith.Modules.Catalog.Features.Products.Queries;

public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, IReadOnlyList<ProductDto>>
{
    private readonly CatalogRepository _repository;

    public GetAllProductsQueryHandler(CatalogRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _repository.GetAllProductsAsync(cancellationToken);
        return products.Adapt<IReadOnlyList<ProductDto>>();
    }
}
