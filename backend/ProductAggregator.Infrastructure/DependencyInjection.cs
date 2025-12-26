using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductAggregator.Infrastructure.Mappers;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Infrastructure.Data.Repositories;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Infrastructure.Services.AI;
using ProductAggregator.Infrastructure.Options;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

namespace ProductAggregator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(opts =>
           opts.UseNpgsql(connectionString, o => o.UseVector())
        );
        
        services.AddOptionsWithValidateOnStart<OllamaOptions>()
            .BindConfiguration("Ollama");
        
        services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<OllamaOptions>>().Value; 
            
            client.BaseAddress = new Uri(options.BaseUrl);
        });
        
        //services
        services.AddScoped<IContextProviderService, ContextProviderService>();
        services.AddScoped<IReasoningService<VendorProductMatchingData, VendorProductMatchResponse>, ReasoningService>();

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