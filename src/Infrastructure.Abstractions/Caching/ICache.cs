using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.Caching.Abstractions;

/// <summary>
/// Кэш
/// </summary>
public interface ICache
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T">Тип кэшированного объекта</typeparam>
    /// <param name="key">Ключ кэша</param>
    /// <param name="factory"></param>
    /// <param name="options">Параметры хранения записи</param>
    /// <param name="tags">Список тегов</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public ValueTask<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, ValueTask<T>> factory,
        CacheEntryOptions options = default, IEnumerable<string>? tags = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Помещает объект в кэш, перезаписывая существующее значение, если ключ уже присутствует
    /// </summary>
    /// <typeparam name="T">Тип кэшированного объекта</typeparam>
    /// <param name="key">Ключ кэша</param>
    /// <param name="value">Объект, который требуется поместить или обновить в кэше</param>
    /// <param name="options">Параметры хранения записи</param>
    /// <param name="tags">Список тегов</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public ValueTask SetAsync<T>(string key, T value, CacheEntryOptions options = default,
        IEnumerable<string>? tags = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет запись из кэша по точному совпадению ключа
    /// </summary>
    /// <param name="key">Ключ кэша</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет запись из кэша по точному совпадению ключа
    /// </summary>
    /// <param name="keys">Список ключей кэша</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public ValueTask RemoveAsync(IEnumerable<string> keys, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет все записи из кэша, ключи которых соответствуют тегу
    /// </summary>
    /// <param name="tag">Тег</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет все записи из кэша, ключи которых соответствуют списку тегов
    /// </summary>
    /// <param name="tags">Список тегов</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public ValueTask RemoveByTagsAsync(IEnumerable<string> tags, CancellationToken cancellationToken = default);

    /// <summary>
    /// Полностью очищает всё содержимое кэша, удаляя все существующие записи
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    public ValueTask ClearAllAsync(CancellationToken cancellationToken = default);
}
