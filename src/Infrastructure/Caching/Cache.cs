using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Infrastructure.Caching.Abstractions;

namespace LoyaltyNet.Infrastructure.Caching;

/// <inheritdoc/>
internal sealed class Cache(ICacheProvider provider) : ICache
{
    private static readonly TimeSpan _defaultCacheLifeTime = TimeSpan.FromMinutes(30);

    /// <inheritdoc/>
    public ValueTask<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory,
        CacheEntryOptions options = default, IEnumerable<string>? tags = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(factory);

        return provider.GetOrCreateAsync(key, factory, options.Expiration ?? _defaultCacheLifeTime, tags ?? [], cancellationToken);
    }

    /// <inheritdoc/>
    public ValueTask SetAsync<T>(string key, T value, CacheEntryOptions options = default,
        IEnumerable<string>? tags = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        return provider.SetAsync(key, value, options.Expiration ?? _defaultCacheLifeTime, tags ?? [], cancellationToken);
    }

    /// <inheritdoc/>
    public ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        return provider.RemoveAsync(key, cancellationToken);
    }

    public ValueTask RemoveAsync(IEnumerable<string> keys, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(keys);

        return provider.RemoveAsync(keys, cancellationToken);
    }

    /// <inheritdoc/>
    public ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tag);

        return provider.RemoveByTagAsync(tag, cancellationToken);
    }

    /// <inheritdoc/>
    public ValueTask RemoveByTagsAsync(IEnumerable<string> tags, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tags);

        return provider.RemoveByTagsAsync(tags, cancellationToken);
    }

    /// <inheritdoc/>
    public ValueTask ClearAllAsync(CancellationToken cancellationToken = default)
    {
        return provider.ClearAllAsync(cancellationToken);
    }
}
