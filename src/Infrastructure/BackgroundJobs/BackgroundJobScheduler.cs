using System;
using System.Threading.Tasks;
using LoyaltyNet.Infrastructure.BackgroundJobs.Abstractions;
using Microsoft.Extensions.Logging;

namespace LoyaltyNet.Infrastructure.BackgroundJobs;

#pragma warning disable S2139

/// <inheritdoc/>
internal sealed class BackgroundJobScheduler(IBackgroundJobProvider provider, ILogger<BackgroundJobScheduler> logger)
    : IBackgroundJobScheduler
{
    /// <inheritdoc/>
    public async Task<string> EnqueueAsync<TJob>(TJob job, BackgroundJobPriority? priority = default)
        where TJob : IBackgroundJob
    {
        ArgumentNullException.ThrowIfNull(job);

        try
        {
            var jobId = await provider.EnqueueAsync(job, priority ?? BackgroundJobPriority.Normal);

            logger.LogInformation(
                "Enqueued background job {JobId} of type {Job}",
                jobId,
                typeof(TJob).Name);

            return jobId;
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to enqueue background job of type {Job}",
                typeof(TJob).Name);

            throw;
        }
    }

    /// <inheritdoc/>
    public Task<string> ScheduleAsync<TJob>(TJob job, TimeSpan delay, BackgroundJobPriority? priority = default)
        where TJob : IBackgroundJob
    {
        return ScheduleAsync(job, DateTimeOffset.UtcNow.Add(delay), priority);
    }

    /// <inheritdoc/>
    public async Task<string> ScheduleAsync<TJob>(TJob job, DateTimeOffset enqueueAt, BackgroundJobPriority? priority = default)
        where TJob : IBackgroundJob
    {
        ArgumentNullException.ThrowIfNull(job);

        try
        {
            var jobId = await provider.ScheduleAsync(
                job,
                enqueueAt,
                priority ?? BackgroundJobPriority.Normal);

            logger.LogInformation(
                "Scheduled background job {JobId} of type {Job} at {EnqueueAt}",
                jobId,
                typeof(TJob).Name,
                enqueueAt);

            return jobId;
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to schedule background job of type {Job} at {EnqueueAt}",
                typeof(TJob).Name,
                enqueueAt);

            throw;
        }
    }

    public async Task<string> AddOrUpdateRecurringAsync<TJob>(string cronExpression)
        where TJob : IBackgroundRecurringJob
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cronExpression);

        try
        {
            var jobId = await provider.AddOrUpdateRecurringAsync<TJob>(cronExpression);

            logger.LogInformation(
                "Scheduled background recurring job {JobId} of type {Job} with cron expression {CronExpression}",
                jobId,
                typeof(TJob).Name,
                cronExpression);

            return jobId;
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to schedule background recurring job of type {Job} with cron expression {CronExpression}",
                typeof(TJob).Name,
                cronExpression);

            throw;
        }
    }
}

#pragma warning restore S2139
