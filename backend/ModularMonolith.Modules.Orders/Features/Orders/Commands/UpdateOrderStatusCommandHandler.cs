using MediatR;
using ModularMonolith.Modules.Orders.Entities;
using ModularMonolith.Modules.Orders.Repositories;

namespace ModularMonolith.Modules.Orders.Features.Orders.Commands;

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, bool>
{
    private readonly OrderRepository _repository;

    public UpdateOrderStatusCommandHandler(OrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (order is null) return false;

        var status = Enum.Parse<OrderStatus>(request.Status);

        switch (status)
        {
            case OrderStatus.Confirmed:
                order.Confirm();
                break;
            case OrderStatus.Shipped:
                order.Ship();
                break;
            case OrderStatus.Delivered:
                order.Deliver();
                break;
            case OrderStatus.Cancelled:
                order.Cancel();
                break;
            default:
                return false;
        }

        await _repository.UpdateAsync(order, cancellationToken);
        return true;
    }
}
