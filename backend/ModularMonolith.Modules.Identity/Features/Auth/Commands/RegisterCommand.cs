using MediatR;
using ModularMonolith.Modules.Identity.Contracts;

namespace ModularMonolith.Modules.Identity.Features.Auth.Commands;

public record RegisterCommand(string Email, string Password, string FirstName, string LastName) : IRequest<AuthResponse>;
