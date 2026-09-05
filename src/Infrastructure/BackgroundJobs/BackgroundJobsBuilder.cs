using Microsoft.Extensions.DependencyInjection;

namespace LoyaltyNet.Infrastructure.BackgroundJobs;

public sealed class BackgroundJobsBuilder(IServiceCollection services)
{
    internal IServiceCollection Services { get; } = services;
}
