using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;

namespace LoyaltyNet.Infrastructure.Caching.Hybrid;

/// <inheritdoc/>
internal class HybridCacheProvider(HybridCache hybridCache) : ICacheProvider
{
    /// <inheritdoc/>
    public ValueTask<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, ValueTask<T>> factory,
        TimeSpan expiration,
        IEnumerable<string> tags,
        CancellationToken cancellationToken)
    {
        return hybridCache.GetOrCreateAsync(key, factory, CreateOptions(expiration), tags, cancellationToken);
    }

    /// <inheritdoc/>
    public ValueTask SetAsync<T>(
        string key,
        T value,
        TimeSpan expiration,
        IEnumerable<string> tags,
        CancellationToken cancellationToken)
    {
        return hybridCache.SetAsync(key, value, CreateOptions(expiration), tags, cancellationToken);
    }

    /// <inheritdoc/>
    public ValueTask RemoveAsync(string key, CancellationToken cancellationToken)
        => hybridCache.RemoveAsync(key, cancellationToken);

    /// <inheritdoc/>
    public ValueTask RemoveAsync(IEnumerable<string> keys, CancellationToken cancellationToken)
        => hybridCache.RemoveAsync(keys, cancellationToken);

    /// <inheritdoc/>
    public ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken)
        => hybridCache.RemoveByTagAsync(tag, cancellationToken);

    /// <inheritdoc/>
    public ValueTask RemoveByTagsAsync(IEnumerable<string> tags, CancellationToken cancellationToken)
        => hybridCache.RemoveByTagAsync(tags, cancellationToken);

    /// <inheritdoc/>
    public ValueTask ClearAllAsync(CancellationToken cancellationToken)
        => hybridCache.RemoveByTagAsync("*", cancellationToken);

    protected virtual HybridCacheEntryOptions CreateOptions(TimeSpan expiration)
    {
        // Для L1 (локальной памяти) ставим время жизни короче, чем для Redis (например, максимум 2 минуты),
        // чтобы соседние инстансы приложения быстрее подхватывали обновления из Redis.
        var localExpiration = expiration > TimeSpan.FromMinutes(2)
            ? TimeSpan.FromMinutes(2)
            : expiration;

        return new HybridCacheEntryOptions
        {
            Expiration = expiration,
            LocalCacheExpiration = localExpiration,
            Flags = HybridCacheEntryFlags.None
        };
    }
}
