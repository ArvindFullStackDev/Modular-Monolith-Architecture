using Mapster;
using MediatR;
using ModularMonolith.Modules.Catalog.Contracts;
using ModularMonolith.Modules.Catalog.Repositories;

namespace ModularMonolith.Modules.Catalog.Features.Categories.Queries;

public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, IReadOnlyList<CategoryDto>>
{
    private readonly CatalogRepository _repository;

    public GetAllCategoriesQueryHandler(CatalogRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _repository.GetAllCategoriesAsync(cancellationToken);
        return categories.Adapt<IReadOnlyList<CategoryDto>>();
    }
}
