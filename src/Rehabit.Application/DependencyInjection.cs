using Microsoft.Extensions.DependencyInjection;

namespace Rehabit.Application;

public static class DependencyInjection
{
    /// <summary>Registers use cases, validators and application services.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
