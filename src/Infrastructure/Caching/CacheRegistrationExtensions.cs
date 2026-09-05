using System;
using System.Linq;
using LoyaltyNet.Infrastructure.Caching.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace LoyaltyNet.Infrastructure.Caching;

public static class CacheRegistrationExtensions
{
    public static IServiceCollection AddCaching(this IServiceCollection services, Action<ICacheBuilder> setupAction)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(setupAction);

        if (services.Any(descriptor => descriptor.ServiceType == typeof(ICache)))
        {
            throw new InvalidOperationException($"{nameof(ICache)} has already been registered");
        }

        var builder = new CacheBuilder(services);
        setupAction(builder);

        services.AddSingleton<ICache, Cache>();

        return services;
    }
}
