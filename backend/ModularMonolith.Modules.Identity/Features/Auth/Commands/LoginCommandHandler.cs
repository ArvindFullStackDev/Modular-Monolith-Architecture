using MediatR;
using Microsoft.AspNetCore.Identity;
using ModularMonolith.Modules.Identity.Contracts;
using ModularMonolith.Modules.Identity.Entities;
using ModularMonolith.Modules.Identity.Services;

namespace ModularMonolith.Modules.Identity.Features.Auth.Commands;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse?>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(UserManager<ApplicationUser> userManager, IJwtService jwtService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
    }

    public async Task<AuthResponse?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null) return null;

        var valid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!valid) return null;

        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwtService.GenerateToken(user, roles);

        return new AuthResponse(token, user.Email!, user.FirstName, user.LastName);
    }
}
