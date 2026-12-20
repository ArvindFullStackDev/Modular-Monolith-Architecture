using MediatR;

namespace ModularMonolith.Modules.Orders.Features.Orders.Commands;

public record UpdateOrderStatusCommand(Guid Id, string Status) : IRequest<bool>;
