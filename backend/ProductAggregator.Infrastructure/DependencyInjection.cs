using System.Data;
using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Npgsql;
using ProductAggregator.Application.Abstractions;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Application.AI.ProductCategorization;
using ProductAggregator.Application.AI.VendorProductMatching;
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

        services.AddScoped<IDbConnection>(_ => new NpgsqlConnection(connectionString));

        services.AddOptionsWithValidateOnStart<GeneralOptions>().BindConfiguration("General");

        services.AddOptionsWithValidateOnStart<AIClientOptions>().BindConfiguration("AI");

        services.AddOptionsWithValidateOnStart<R2Options>().BindConfiguration("R2");

        services.AddOptionsWithValidateOnStart<RabbitMQOptions>().BindConfiguration("RabbitMQ");

        services
            .AddOptionsWithValidateOnStart<List<string>>()
            .BindConfiguration("VendorsWithouthEan");

        services.AddMemoryCache();

        services.AddSingleton<IAIClientFactory, AIClientFactory>();

        services.AddChatClient(sp =>
        {
            var factory = sp.GetRequiredService<IAIClientFactory>();
            return factory.CreateChatClient();
        });

        services.AddEmbeddingGenerator(sp =>
        {
            var factory = sp.GetRequiredService<IAIClientFactory>();
            return factory.CreateEmbeddingGenerator();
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
        services.AddScoped<IPrompt<ProductCategorizationRequest>, CategorizeProductPrompt>();

        //services
        services.AddScoped<
            IContextProviderService<VendorProductContextRequest, VendorProductContextResponse>,
            ContextProviderService
        >();
        services.AddScoped<
            IContextProviderService<
                ProductCategorizationContextRequest,
                ProductCategorizationContextResponse
            >,
            CategoryContextProviderService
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
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();

        services.AddQuartz(q =>
        {
            var publishOutboxJobKey = new JobKey("PublishOutboxMessagesJob");
            q.AddJob<PublishOutboxMessagesJob>(opts => opts.WithIdentity(publishOutboxJobKey));

            q.AddTrigger(opts =>
                opts.ForJob(publishOutboxJobKey)
                    .WithIdentity("PublishOutboxMessagesJob-trigger")
                    .WithSimpleSchedule(schedule =>
                        schedule.WithIntervalInSeconds(1).RepeatForever()
                    )
            );

            var cleanOutboxJobKey = new JobKey("CleanOutboxMessagesJob");
            q.AddJob<CleanOutboxMessagesJob>(opts => opts.WithIdentity(cleanOutboxJobKey));

            q.AddTrigger(opts =>
                opts.ForJob(cleanOutboxJobKey)
                    .WithIdentity("CleanOutboxMessagesJob-trigger")
                    .WithSimpleSchedule(schedule => schedule.WithIntervalInHours(1).RepeatForever())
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
