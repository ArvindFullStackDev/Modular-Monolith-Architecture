using Microsoft.Extensions.DependencyInjection;

namespace ModularMonolith.SharedKernel;

public static class SharedKernelModule
{
    public static IServiceCollection AddSharedKernel(this IServiceCollection services)
    {
        return services;
    }
}
