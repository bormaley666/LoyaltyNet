using System;
using System.Threading.Tasks;
using Hangfire;
using LoyaltyNet.Infrastructure.BackgroundJobs.Abstractions;

namespace LoyaltyNet.Infrastructure.BackgroundJobs.Hangfire;

/// <inheritdoc/>
internal sealed class HangfireBackgroundJobProvider : IBackgroundJobProvider
{
    /// <inheritdoc/>
    public Task<string> EnqueueAsync<TJob>(TJob job, BackgroundJobPriority priority)
        where TJob : IBackgroundJob
    {
        var queue = HangfireBackgroundJobConstants.GetQueue(priority);

        var jobId = BackgroundJob.Enqueue<HangfireBackgroundJobExecutor<TJob>>(
            queue,
            executor => executor.ExecuteAsync(job));

        return Task.FromResult(jobId);
    }

    /// <inheritdoc/>
    public Task<string> ScheduleAsync<TJob>(TJob job, DateTimeOffset enqueueAt, BackgroundJobPriority priority)
        where TJob : IBackgroundJob
    {
        var queue = HangfireBackgroundJobConstants.GetQueue(priority);

        var jobId = BackgroundJob.Schedule<HangfireBackgroundJobExecutor<TJob>>(
            queue,
            executor => executor.ExecuteAsync(job),
            enqueueAt);

        return Task.FromResult(jobId);
    }

    /// <inheritdoc/>
    public Task<string> AddOrUpdateRecurringAsync<TJob>(string cronExpression)
        where TJob : IBackgroundRecurringJob
    {
        var jobId = typeof(TJob).FullName!;

        RecurringJob.AddOrUpdate<HangfireBackgroundRecurringJobExecutor<TJob>>(
            jobId,
            HangfireBackgroundJobConstants.RecurringQueue,
            executor => executor.ExecuteAsync(),
            cronExpression,
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Local
            });

        return Task.FromResult(jobId);
    }
}
