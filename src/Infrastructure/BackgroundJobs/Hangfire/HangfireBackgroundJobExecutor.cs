using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Hangfire;
using LoyaltyNet.Infrastructure.BackgroundJobs.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LoyaltyNet.Infrastructure.BackgroundJobs.Hangfire;

/// <summary>
/// ctor
/// </summary>
/// <param name="serviceScopeFactory"></param>
/// <param name="logger"></param>
/// <exception cref="ArgumentNullException"></exception>
internal sealed class HangfireBackgroundJobExecutor<TJob>(IServiceScopeFactory serviceScopeFactory, ILogger<HangfireBackgroundJobExecutor<TJob>> logger)
    where TJob : IBackgroundJob
{
    [JobDisplayName("{0}")]
    [AutomaticRetry(
        Attempts = 3,
        OnAttemptsExceeded = AttemptsExceededAction.Fail)]
    public async Task ExecuteAsync(TJob job)
    {
        ArgumentNullException.ThrowIfNull(job);

        var stopwatch = Stopwatch.StartNew();

        try
        {
            logger.LogInformation("Starting execution task {Name}", typeof(TJob).Name);

            await ExecuteJobAsync(job);

            stopwatch.Stop();

            logger.LogInformation(
                "Successfully completed job {Job} in {ElapsedMs} ms",
                typeof(TJob).Name,
                stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            logger.LogError(ex,
                "Failed to execute job {Job} in {ElapsedMs} ms",
                typeof(TJob).Name,
                stopwatch.ElapsedMilliseconds);

            throw;
        }
    }

    private async Task ExecuteJobAsync(TJob job)
    {
        await using var scope = serviceScopeFactory.CreateAsyncScope();

        var handler = scope.ServiceProvider.GetRequiredService<IBackgroundJobHandler<TJob>>();

        await handler.HandleAsync(job, CancellationToken.None);
    }
}
