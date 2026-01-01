using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Infrastructure.Data.Repositories;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Infrastructure.Services.AI;
using ProductAggregator.Infrastructure.Options;
using Microsoft.Extensions.AI;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;
using OllamaSharp;
using Microsoft.Extensions.Options;
using ProductAggregator.Infrastructure.Services.AI.Prompts;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.PriceAggregate;
using Quartz;
using Quartz.AspNetCore;
using ProductAggregator.Infrastructure.BackgroundJobs;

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
        
        services.AddChatClient(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<OllamaOptions>>().Value;
            
            var client = new OllamaApiClient(new Uri(settings.BaseUrl), settings.Chat.Model);

            return client;
        });
        
        services.AddEmbeddingGenerator(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<OllamaOptions>>().Value;  
            
            var client = new OllamaApiClient(new Uri(settings.BaseUrl), settings.Embedding.Model);
            
            return client;
        });
        
        //prompts
        services.AddScoped<IPrompt<VendorProductMatchRequest>, MatchVendorProductPrompt>();

        //services
        services.AddScoped<IContextProviderService, ContextProviderService>();

        //repos
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IVendorRepository, VendorRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IVendorProductRepository, VendorProductRepository>();
        services.AddScoped<IPriceRepository, PriceRepository>();
        
        services.AddQuartz(q =>
        {
            var jobKey = new JobKey("PublishOutboxMessagesJob"); 
            q.AddJob<PublishOutboxMessagesJob>(opts => opts.WithIdentity(jobKey));
            
            q.AddTrigger(opts => opts
                .ForJob(jobKey)                
                .WithIdentity("PublishOutboxMessagesJob-trigger")
                .WithSimpleSchedule(schedule => schedule
                    .WithIntervalInSeconds(10)
                    .RepeatForever())
            );
        });
        
        services.AddQuartzServer(options =>
        {
            options.WaitForJobsToComplete = true;
            options.AwaitApplicationStarted = true;
        });

        return services;
    }
}