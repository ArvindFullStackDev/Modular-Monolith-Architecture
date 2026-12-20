using Mapster;
using MediatR;
using ModularMonolith.Modules.Orders.Entities;
using ModularMonolith.Modules.Orders.Repositories;

namespace ModularMonolith.Modules.Orders.Features.Orders.Commands;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Contracts.OrderDto>
{
    private readonly OrderRepository _repository;

    public CreateOrderCommandHandler(OrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<Contracts.OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = Order.Create(request.CustomerName, request.CustomerEmail, request.ShippingAddress);

        foreach (var item in request.Items)
        {
            order.AddItem(item.ProductId, item.ProductName, item.UnitPrice, item.Quantity);
        }

        var created = await _repository.AddAsync(order, cancellationToken);
        return created.Adapt<Contracts.OrderDto>();
    }
}
