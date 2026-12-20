using MediatR;
using ModularMonolith.Modules.Orders.Contracts;

namespace ModularMonolith.Modules.Orders.Features.Orders.Commands;

public record CreateOrderCommand(string CustomerName, string CustomerEmail, string ShippingAddress, List<CreateOrderItemRequest> Items)
    : IRequest<OrderDto>;
