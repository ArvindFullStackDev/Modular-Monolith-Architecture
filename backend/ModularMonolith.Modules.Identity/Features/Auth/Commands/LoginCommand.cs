using MediatR;
using ModularMonolith.Modules.Identity.Contracts;

namespace ModularMonolith.Modules.Identity.Features.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse?>;
