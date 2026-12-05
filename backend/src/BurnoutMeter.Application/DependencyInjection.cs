using Microsoft.Extensions.DependencyInjection;

namespace BurnoutMeter.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
