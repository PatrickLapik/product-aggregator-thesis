using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Options;
using ProductAggregator.Infrastructure.BackgroundJobs;
using Quartz;
using Quartz.AspNetCore;

namespace ProductAggregator.Infrastructure.ServiceCollectionConfigurations;

public static class QuartzServiceCollectionConfig
{
    public static IServiceCollection AddQuartzConfig(this IServiceCollection services)
    {
        services.ConfigureOptions<QuartzOptionsSetup>();

        services.AddQuartz();

        services.AddQuartzServer(options =>
        {
            options.WaitForJobsToComplete = true;
            options.AwaitApplicationStarted = true;
        });

        return services;
    }
}

public class QuartzOptionsSetup(IOptions<OutboxOptions> outboxOptions)
    : IConfigureOptions<QuartzOptions>
{
    private readonly OutboxOptions _outboxOptions = outboxOptions.Value;

    public void Configure(QuartzOptions options)
    {
        foreach (var i in Enumerable.Range(0, _outboxOptions.JobConcurrentInstances))
        {
            var publishOutboxJobKey = new JobKey($"PublishOutboxMessagesJob-{i}");
            options.AddJob<PublishOutboxMessagesJob>(opts =>
                opts.WithIdentity(publishOutboxJobKey)
            );

            options.AddTrigger(opts =>
                opts.ForJob(publishOutboxJobKey)
                    .WithIdentity($"PublishOutboxMessagesJob-trigger-{i}")
                    .UsingJobData("CurrentPollDelay", _outboxOptions.MinPollDelaySeconds)
                    .StartAt(DateTimeOffset.UtcNow.AddSeconds(i * 5))
            );
        }

        var cleanOutboxJobKey = new JobKey("CleanOutboxMessagesJob");
        options.AddJob<CleanOutboxMessagesJob>(opts => opts.WithIdentity(cleanOutboxJobKey));

        options.AddTrigger(opts =>
            opts.ForJob(cleanOutboxJobKey)
                .WithIdentity("CleanOutboxMessagesJob-trigger")
                .WithSimpleSchedule(schedule => schedule.WithIntervalInHours(1).RepeatForever())
        );
    }
}
