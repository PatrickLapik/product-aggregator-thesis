using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ProductAggregator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionStrign)
    {
        services.AddDbContext<AppDbContext>(opts =>
           opts.UseNpgsql(connectionStrign)
        );

        return services;
    }
}