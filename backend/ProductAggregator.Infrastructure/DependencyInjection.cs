using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductAggregator.Infrastructure.Mappers;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Infrastructure.Data.Repositories;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Infrastructure.Services.AI;
using ProductAggregator.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace ProductAggregator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(opts =>
           opts.UseNpgsql(connectionString, o => o.UseVector())
        );
        
        services.AddOptionsWithValidateOnStart<OllamaEmbeddingOptions>()
            .BindConfiguration("Ollama:Embedding");
        
        services.AddHttpClient<IEmbeddingGenerator, OllamaEmbeddingGenerator>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<OllamaEmbeddingOptions>>().Value; 
            
            client.BaseAddress = new Uri(options.BaseUrl);
        });
        
        //repos        
        services.AddScoped<IVendorRepository, VendorRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IVendorProductRepository, VendorProductRepository>();
        
        //mappers
        services.AddScoped<VendorMapper>();
        services.AddScoped<ProductMapper>();
        services.AddScoped<VendorProductMapper>();
        services.AddScoped<CategoryMapper>();

        return services;
    }
}