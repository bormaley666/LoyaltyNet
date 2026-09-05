using LoyaltyNet.Infrastructure.StartupTasks.Abstractions;
using LoyaltyNet.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace LoyaltyNet.Infrastructure.StartupTasks;

public static class StartupTaskServiceCollectionExtensions
{
    public static IServiceCollection AddStartupTasks(this IServiceCollection services)
    {
        services.AddHostedService<StartupTaskHostedService>();

        foreach (var startupTask in AssemblyScanner.GetImplementationsOf<IStartupTask>())
        {
            services.AddScoped(typeof(IStartupTask), startupTask);
        }

        return services;
    }
}
