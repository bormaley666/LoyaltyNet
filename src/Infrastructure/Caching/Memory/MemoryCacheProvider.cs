using System;
using LoyaltyNet.Infrastructure.Caching.Hybrid;
using Microsoft.Extensions.Caching.Hybrid;

namespace LoyaltyNet.Infrastructure.Caching.Memory;

/// <inheritdoc/>
internal sealed class MemoryCacheProvider(HybridCache hybridCache) : HybridCacheProvider(hybridCache)
{
    protected override HybridCacheEntryOptions CreateOptions(TimeSpan expiration)
    {
        return new HybridCacheEntryOptions
        {
            Expiration = expiration,
            LocalCacheExpiration = expiration,
            Flags = HybridCacheEntryFlags.DisableDistributedCache
        };
    }
}
