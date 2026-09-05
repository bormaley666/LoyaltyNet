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
///
/// </summary>
/// <typeparam name="TJob"></typeparam>
/// <param name="serviceScopeFactory"></param>
/// <param name="logger"></param>
internal sealed class HangfireBackgroundRecurringJobExecutor<TJob>(IServiceScopeFactory serviceScopeFactory, ILogger<HangfireBackgroundRecurringJobExecutor<TJob>> logger)
    where TJob : IBackgroundRecurringJob
{
    [AutomaticRetry(Attempts = 0)]
    [DisableConcurrentExecution(timeoutInSeconds: 30)]
    public async Task ExecuteAsync()
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            logger.LogInformation("Starting background recurring job {Job}", typeof(TJob).Name);

            await ExecuteTaskAsync();

            stopwatch.Stop();

            logger.LogInformation(
                "Successfully completed background recurring job {Job} in {ElapsedMilliseconds} ms",
                typeof(TJob).Name,
                stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            logger.LogError(ex,
                "Background recurring job {Job} failed after {ElapsedMilliseconds} ms",
                typeof(TJob).Name,
                stopwatch.ElapsedMilliseconds);

            throw;
        }
    }

    private async Task ExecuteTaskAsync()
    {
        await using var scope = serviceScopeFactory.CreateAsyncScope();

        var job = scope.ServiceProvider.GetRequiredService<TJob>();

        await job.ExecuteAsync(CancellationToken.None);
    }
}
