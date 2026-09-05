using System;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;

namespace LoyaltyNet.Infrastructure.Caching.Memory;

/// <summary>
/// 
/// </summary>
public static class MemoryCacheProviderBuilderExtensions
{
    public static ICacheBuilder UseMemory(this ICacheBuilder builder, Action<MemoryCacheProviderOptions> setupAction)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(setupAction);

        if (builder.Services.Any(descriptor => descriptor.ServiceType == typeof(ICacheProvider)))
        {
            throw new InvalidOperationException($"{nameof(ICacheProvider)} has already been registered");
        }

        var options = new MemoryCacheProviderOptions();
        setupAction(options);

        builder.Services.AddMemoryCache(opt =>
        {
            opt.SizeLimit = options.SizeLimit; // Лимит памяти (например, 50 МБ)
            opt.CompactionPercentage = 0.25;  // Очищать 25% при достижении лимита
            opt.ExpirationScanFrequency = TimeSpan.FromMinutes(1);
        });

        // 2. Подключаем HybridCache (он подхватит уже настроенный IMemoryCache)
        builder.Services.AddHybridCache(opt =>
        {
            opt.MaximumPayloadBytes = 1024 * 1024; // Макс. размер одной записи (1 МБ)
            opt.MaximumKeyLength = 1024;           // Макс. длина ключа
        });

        builder.Services.AddSingleton<ICacheProvider, MemoryCacheProvider>();

        return builder;
    }
}
