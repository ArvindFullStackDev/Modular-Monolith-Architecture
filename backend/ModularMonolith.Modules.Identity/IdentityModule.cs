using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModularMonolith.Modules.Identity.DbContexts;
using ModularMonolith.Modules.Identity.Services;

namespace ModularMonolith.Modules.Identity;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<IdentityAppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IJwtService, JwtService>();

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(IdentityModule).Assembly));

        return services;
    }
}
