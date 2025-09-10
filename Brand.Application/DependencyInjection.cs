using Microsoft.Extensions.DependencyInjection;

namespace Brand.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<Services.IMarcaAutoService, Services.MarcaAutoService>();
        return services;
    }
}
