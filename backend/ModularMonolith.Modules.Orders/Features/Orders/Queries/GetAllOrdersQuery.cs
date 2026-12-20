using MediatR;
using ModularMonolith.Modules.Orders.Contracts;

namespace ModularMonolith.Modules.Orders.Features.Orders.Queries;

public record GetAllOrdersQuery : IRequest<IReadOnlyList<OrderDto>>;
