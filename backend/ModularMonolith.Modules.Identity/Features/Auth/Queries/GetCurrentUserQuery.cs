using MediatR;
using ModularMonolith.Modules.Identity.Contracts;

namespace ModularMonolith.Modules.Identity.Features.Auth.Queries;

public record GetCurrentUserQuery(Guid UserId) : IRequest<UserDto?>;
