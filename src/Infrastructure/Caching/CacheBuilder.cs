using Microsoft.Extensions.DependencyInjection;

namespace LoyaltyNet.Infrastructure.Caching;

internal sealed class CacheBuilder(IServiceCollection services) : ICacheBuilder
{
    public IServiceCollection Services => services;
}
