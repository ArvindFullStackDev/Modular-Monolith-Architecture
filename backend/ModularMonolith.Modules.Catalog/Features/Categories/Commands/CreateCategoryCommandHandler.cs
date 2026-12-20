using Mapster;
using MediatR;
using ModularMonolith.Modules.Catalog.Contracts;
using ModularMonolith.Modules.Catalog.Entities;
using ModularMonolith.Modules.Catalog.Repositories;

namespace ModularMonolith.Modules.Catalog.Features.Categories.Commands;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    private readonly CatalogRepository _repository;

    public CreateCategoryCommandHandler(CatalogRepository repository)
    {
        _repository = repository;
    }

    public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = Category.Create(request.Name, request.Description);
        var created = await _repository.AddCategoryAsync(category, cancellationToken);
        return created.Adapt<CategoryDto>();
    }
}
