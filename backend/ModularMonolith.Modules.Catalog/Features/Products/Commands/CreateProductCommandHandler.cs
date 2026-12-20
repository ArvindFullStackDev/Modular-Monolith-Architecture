using Mapster;
using MediatR;
using ModularMonolith.Modules.Catalog.Contracts;
using ModularMonolith.Modules.Catalog.Entities;
using ModularMonolith.Modules.Catalog.Repositories;

namespace ModularMonolith.Modules.Catalog.Features.Products.Commands;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly CatalogRepository _repository;

    public CreateProductCommandHandler(CatalogRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = Product.Create(
            request.Name,
            request.Price,
            request.CategoryId,
            request.Description,
            request.ImageUrl,
            request.StockQuantity);

        var created = await _repository.AddProductAsync(product, cancellationToken);
        return created.Adapt<ProductDto>();
    }
}
