using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductAggregator.Infrastructure.Mappers;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Infrastructure.Data.Repositories;

namespace ProductAggregator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(opts =>
           opts.UseNpgsql(connectionString)
        );

        //repos        
        services.AddScoped<IVendorRepository, VendorRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        
        //mappers
        services.AddScoped<VendorMapper>();
        services.AddScoped<ProductMapper>();
        services.AddScoped<VendorProductMapper>();
        services.AddScoped<CategoryMapper>();

        return services;
    }
}