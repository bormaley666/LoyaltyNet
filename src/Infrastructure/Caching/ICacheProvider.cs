using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.Caching;

internal interface ICacheProvider
{
    public ValueTask<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory,
        TimeSpan expiration, IEnumerable<string> tags, CancellationToken cancellationToken);

    public ValueTask SetAsync<T>(string key, T value, TimeSpan expiration, IEnumerable<string> tags, CancellationToken cancellationToken);

    public ValueTask RemoveAsync(string key, CancellationToken cancellationToken);

    public ValueTask RemoveAsync(IEnumerable<string> keys, CancellationToken cancellationToken);

    public ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken);

    public ValueTask RemoveByTagsAsync(IEnumerable<string> tags, CancellationToken cancellationToken);

    public ValueTask ClearAllAsync(CancellationToken cancellationToken);
}
