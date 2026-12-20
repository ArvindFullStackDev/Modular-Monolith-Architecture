using Mapster;
using MediatR;
using ModularMonolith.Modules.Orders.Contracts;
using ModularMonolith.Modules.Orders.Repositories;

namespace ModularMonolith.Modules.Orders.Features.Orders.Queries;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    private readonly OrderRepository _repository;

    public GetOrderByIdQueryHandler(OrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return order?.Adapt<OrderDto>();
    }
}
