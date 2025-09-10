using Brand.Domain.Abstractions.Repositories;
using Brand.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Brand.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Repositorios
        services.AddScoped<IMarcaAutoRepository, MarcaAutoRepository>();
        return services;
    }
}
