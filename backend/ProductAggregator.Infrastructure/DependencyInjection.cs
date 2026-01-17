using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Infrastructure.Data.Repositories;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Infrastructure.AI;
using ProductAggregator.Infrastructure.Options;
using Microsoft.Extensions.AI;
using OllamaSharp;
using Microsoft.Extensions.Options;
using ProductAggregator.Infrastructure.AI.Prompts;
using ProductAggregator.Domain.Abstractions;
using Quartz;
using Quartz.AspNetCore;
using ProductAggregator.Infrastructure.BackgroundJobs;
using Amazon.S3;
using ProductAggregator.Application.Abstractions;
using ProductAggregator.Infrastructure.Services.ObjectStorages;
using ProductAggregator.Infrastructure.Services.Clients;
using ProductAggregator.Application.AI.VendorProductMatching;
using ProductAggregator.Infrastructure.BackgroundServices;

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
        
        services.AddOptionsWithValidateOnStart<R2Options>()
            .BindConfiguration("R2");
        
        services.AddOptionsWithValidateOnStart<RabbitMQOptions>()
            .BindConfiguration("RabbitMQ");
        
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
        
        services.AddSingleton<IAmazonS3>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<R2Options>>().Value;
            
            var config = new AmazonS3Config
            {
                ServiceURL = $"https://{settings.AccountId}.r2.cloudflarestorage.com",
                ForcePathStyle = true,
                UseHttp = false,
            };
            
            var client = new AmazonS3Client(settings.AccessKeyId, settings.SecretAccessKey, config);
            
            return client;
        });
        
        //prompts
        services.AddScoped<IPrompt<VendorProductMatchRequest>, MatchVendorProductPrompt>();

        //services
        services.AddScoped<IContextProviderService<VendorProductContextRequest, VendorProductContextResponse>, ContextProviderService>();
        services.AddSingleton<IObjectStorage, R2ObjectStorage>();
        services.AddHttpClient<IMediaSourceClient, MediaSourceClient>();

        //repos
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IVendorRepository, VendorRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IVendorProductRepository, VendorProductRepository>();
        services.AddScoped<IPriceRepository, PriceRepository>();
        services.AddScoped<IProductMediaRepository, ProductMediaRepository>();
        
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
        
        services.AddHostedService<ScrapedVendorProductConsumerBackgroundService>();

        return services;
    }
}