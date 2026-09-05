using System;
using System.Linq;
using Hangfire;
using Microsoft.Extensions.DependencyInjection;

namespace LoyaltyNet.Infrastructure.BackgroundJobs.Hangfire;

public static class HangfireBackgroundJobProviderBuilderExtensions
{
    public static BackgroundJobsBuilder UseHangfire(this BackgroundJobsBuilder configurator, Action<HangfireBackgroundJobProviderBuilder> setupAction)
    {
        ArgumentNullException.ThrowIfNull(configurator);
        ArgumentNullException.ThrowIfNull(setupAction);

        if (configurator.Services.Any(descriptor => descriptor.ServiceType == typeof(IBackgroundJobProvider)))
        {
            throw new InvalidOperationException(
                $"{nameof(IBackgroundJobProvider)} has already been registered");
        }

        var builder = new HangfireBackgroundJobProviderBuilder();
        setupAction(builder);

        configurator.Services.AddHangfire(builder.Build);

        configurator.Services.AddHangfireServer(options =>
        {
            options.Queues = HangfireBackgroundJobConstants.Queues;
            options.WorkerCount = 10;
            options.ServerName = "background-jobs";
        });

        configurator.Services.AddHangfireServer(options =>
        {
            options.Queues = [HangfireBackgroundJobConstants.RecurringQueue];
            options.WorkerCount = 3;
            options.ServerName = "background-recurring-jobs";
        });

        configurator.Services.AddSingleton<IBackgroundJobProvider, HangfireBackgroundJobProvider>();

        return configurator;
    }
}
