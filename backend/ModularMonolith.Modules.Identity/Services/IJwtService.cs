using ModularMonolith.Modules.Identity.Entities;

namespace ModularMonolith.Modules.Identity.Services;

public interface IJwtService
{
    string GenerateToken(ApplicationUser user, IList<string> roles);
}
