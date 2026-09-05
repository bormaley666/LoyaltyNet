using System;
using LoyaltyNet.Infrastructure.Caching.Hybrid;
using Microsoft.Extensions.Caching.Hybrid;

namespace LoyaltyNet.Infrastructure.Caching.Redis;

/// <inheritdoc/>
internal sealed class RedisCacheProvider(HybridCache hybridCache) : HybridCacheProvider(hybridCache)
{
    protected override HybridCacheEntryOptions CreateOptions(TimeSpan expiration)
    {
        return new HybridCacheEntryOptions
        {
            Expiration = expiration,
            Flags = HybridCacheEntryFlags.DisableLocalCache
        };
    }
}
