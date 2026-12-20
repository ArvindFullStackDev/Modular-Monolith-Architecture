using MediatR;
using ModularMonolith.Modules.Catalog.Repositories;

namespace ModularMonolith.Modules.Catalog.Features.Products.Commands;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly CatalogRepository _repository;

    public UpdateProductCommandHandler(CatalogRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetProductByIdAsync(request.Id, cancellationToken);
        if (product is null) return false;

        product.UpdateDetails(request.Name, request.Price, request.Description, request.ImageUrl);
        await _repository.UpdateProductAsync(product, cancellationToken);
        return true;
    }
}
