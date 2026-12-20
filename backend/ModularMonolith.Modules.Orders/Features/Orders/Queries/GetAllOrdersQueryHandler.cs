using Mapster;
using MediatR;
using ModularMonolith.Modules.Orders.Contracts;
using ModularMonolith.Modules.Orders.Repositories;

namespace ModularMonolith.Modules.Orders.Features.Orders.Queries;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, IReadOnlyList<OrderDto>>
{
    private readonly OrderRepository _repository;

    public GetAllOrdersQueryHandler(OrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<OrderDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _repository.GetAllAsync(cancellationToken);
        return orders.Adapt<IReadOnlyList<OrderDto>>();
    }
}
