using System;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Infrastructure.StartupTasks.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LoyaltyNet.Infrastructure.StartupTasks;

/// <inheritdoc/>
internal sealed class StartupTaskHostedService(IServiceProvider serviceProvider) : IHostedService
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    /// <inheritdoc/>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();

        foreach (var startupTask in scope.ServiceProvider.GetServices<IStartupTask>())
        {
            await startupTask.ExecuteAsync(cancellationToken);
        }
    }

    /// <inheritdoc/>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
