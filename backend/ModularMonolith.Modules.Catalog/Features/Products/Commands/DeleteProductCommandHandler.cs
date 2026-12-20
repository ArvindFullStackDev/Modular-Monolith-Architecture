using MediatR;
using ModularMonolith.Modules.Catalog.Repositories;

namespace ModularMonolith.Modules.Catalog.Features.Products.Commands;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly CatalogRepository _repository;

    public DeleteProductCommandHandler(CatalogRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetProductByIdAsync(request.Id, cancellationToken);
        if (product is null) return false;

        await _repository.DeleteProductAsync(product, cancellationToken);
        return true;
    }
}
