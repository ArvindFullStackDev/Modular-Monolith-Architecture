using Mapster;
using MediatR;
using Microsoft.AspNetCore.Identity;
using ModularMonolith.Modules.Identity.Contracts;
using ModularMonolith.Modules.Identity.Entities;

namespace ModularMonolith.Modules.Identity.Features.Auth.Queries;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, UserDto?>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public GetCurrentUserQueryHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UserDto?> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        return user?.Adapt<UserDto>();
    }
}
