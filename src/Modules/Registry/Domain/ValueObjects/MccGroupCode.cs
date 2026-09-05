using System;

namespace LoyaltyNet.Modules.Registry.Domain.ValueObjects;

/// <summary>
/// Код MCC-категории
/// </summary>
public readonly struct MccGroupCode : IEquatable<MccGroupCode>
{
    private readonly int _value;

    public static bool IsValid(int value) => value >= 0;

    /// <summary>
    /// ctor
    /// </summary>
    /// <param name="value"></param>
    public MccGroupCode(int value)
    {
        if (!IsValid(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }

        _value = value;
    }

    /// <summary>
    /// Строковое значение кода
    /// </summary>
    public int Value => _value;

    /// <inheritdoc/>
    public override string ToString() => Value.ToString();

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is MccCode other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value;

    #region IEquatable
    public bool Equals(MccGroupCode other) => _value == other._value;
    #endregion

    public static explicit operator int(MccGroupCode code) => code.Value;

    public static explicit operator MccGroupCode(int value) => new(value);

    public static bool operator ==(MccGroupCode left, MccGroupCode right) => left.Equals(right);

    public static bool operator !=(MccGroupCode left, MccGroupCode right) => !(left == right);
}
