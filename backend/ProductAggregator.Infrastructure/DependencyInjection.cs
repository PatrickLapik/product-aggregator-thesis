using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OllamaSharp;
using ProductAggregator.Application.Abstractions;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.AI.VendorProductMatching;
using ProductAggregator.Application.AI.VendorProductParsing;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Infrastructure.AI;
using ProductAggregator.Infrastructure.AI.Prompts;
using ProductAggregator.Infrastructure.BackgroundJobs;
using ProductAggregator.Infrastructure.BackgroundServices;
using ProductAggregator.Infrastructure.Data;
using ProductAggregator.Infrastructure.Data.Repositories;
using ProductAggregator.Infrastructure.Options;
using ProductAggregator.Infrastructure.Services.Clients;
using ProductAggregator.Infrastructure.Services.ObjectStorages;
using Quartz;
using Quartz.AspNetCore;

namespace ProductAggregator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString
    )
    {
        services.AddDbContext<AppDbContext>(opts =>
            opts.UseNpgsql(connectionString, o => o.UseVector())
        );

        services.AddOptionsWithValidateOnStart<OllamaOptions>().BindConfiguration("Ollama");

        services.AddOptionsWithValidateOnStart<R2Options>().BindConfiguration("R2");

        services.AddOptionsWithValidateOnStart<RabbitMQOptions>().BindConfiguration("RabbitMQ");

        services.AddMemoryCache();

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
        services.AddScoped<
            IPrompt<VendorProductDetailParsingRequest>,
            ParseVendorProductDetailsPrompt
        >();

        services.AddScoped<
            IPrompt<VendorProductPriceParsingRequest>,
            ParseVendorProductPricePrompt
        >();

        //services
        services.AddScoped<
            IContextProviderService<VendorProductContextRequest, VendorProductContextResponse>,
            ContextProviderService
        >();
        services.AddSingleton<IObjectStorage, R2ObjectStorage>();
        services.AddHttpClient<IMediaSourceClient, MediaSourceClient>();

        //repos
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IVendorRepository, VendorRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IVendorProductRepository, VendorProductRepository>();
        services.AddScoped<IPriceRepository, PriceRepository>();
        services.AddScoped<IProductMediaRepository, ProductMediaRepository>();
        services.AddScoped<IMeasurementUnitRepository, MeasurementUnitRepository>();

        services.AddQuartz(q =>
        {
            var jobKey = new JobKey("PublishOutboxMessagesJob");
            q.AddJob<PublishOutboxMessagesJob>(opts => opts.WithIdentity(jobKey));

            q.AddTrigger(opts =>
                opts.ForJob(jobKey)
                    .WithIdentity("PublishOutboxMessagesJob-trigger")
                    .WithSimpleSchedule(schedule =>
                        schedule.WithIntervalInSeconds(10).RepeatForever()
                    )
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
