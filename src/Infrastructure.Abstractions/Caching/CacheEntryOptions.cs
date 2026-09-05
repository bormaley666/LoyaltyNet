using System;

namespace LoyaltyNet.Infrastructure.Caching.Abstractions;

public readonly struct CacheEntryOptions : IEquatable<CacheEntryOptions>
{
    /// <summary>
    /// Создает настройки с указанным временем жизни и списком префиксов
    /// </summary>
    public CacheEntryOptions(TimeSpan expiration)
    {
        if (expiration <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(expiration),
                "Время жизни записи в кэше должно быть больше нуля.");
        }

        Expiration = expiration;
    }

    /// <summary>
    /// Продолжительность хранения записи в кэше
    /// </summary>
    public TimeSpan? Expiration { get; }

    public bool Equals(CacheEntryOptions other)
        => Expiration == other.Expiration;

    public override bool Equals(object? obj)
        => obj is CacheEntryOptions other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Expiration);

        return hash.ToHashCode();
    }

    public static bool operator ==(CacheEntryOptions left, CacheEntryOptions right)
        => left.Equals(right);

    public static bool operator !=(CacheEntryOptions left, CacheEntryOptions right)
        => !left.Equals(right);
}
