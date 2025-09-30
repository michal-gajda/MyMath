namespace MyMath.Primitives;

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

public sealed record class Number : INumber<Number>
{
    public Type Type { get; private set; } = typeof(decimal);
    public decimal Value { get; private set; } = default;

    public int Decimals { get; private set; } = 0;
    public MidpointRounding Rounding { get; private set; } = default;

    // Static properties required by INumber<Number>
    public static Number One => new Number(1m);
    public static int Radix => 10;
    public static Number Zero => new Number(0m);
    public static Number AdditiveIdentity => Zero;
    public static Number MultiplicativeIdentity => One;

    public Number(decimal value)
    {
        this.Value = value;
        int[] bits = decimal.GetBits(value);
        this.Decimals = (byte)((bits[3] >> 16) & 0x7F);
    }

    public Number(decimal value, int decimals, MidpointRounding rounding = default) : this(value)
    {
        this.Decimals = decimals;
        this.Rounding = rounding;
    }

    public Number(int value, MidpointRounding rounding = default) : this((decimal)value)
    {
        this.Rounding = rounding;
    }

    // IComparable implementations
    public int CompareTo(object? obj)
    {
        if (obj is null) return 1;
        if (obj is Number other) return CompareTo(other);
        throw new ArgumentException("Object must be of type Number", nameof(obj));
    }

    public int CompareTo(Number? other)
    {
        if (other is null) return 1;
        return Value.CompareTo(other.Value);
    }

    // Static analysis methods
    public static Number Abs(Number value)
    {
        return new Number(Math.Abs(value.Value), value.Decimals, value.Rounding);
    }

    public static bool IsCanonical(Number value)
    {
        return true; // Decimal values in .NET are always canonical
    }

    public static bool IsComplexNumber(Number value)
    {
        return false; // Our Number class represents real numbers only
    }

    public static bool IsEvenInteger(Number value)
    {
        return IsInteger(value) && (long)value.Value % 2 == 0;
    }

    public static bool IsFinite(Number value)
    {
        return true; // Decimal values are always finite
    }

    public static bool IsImaginaryNumber(Number value)
    {
        return false; // Our Number class represents real numbers only
    }

    public static bool IsInfinity(Number value)
    {
        return false; // Decimal values cannot be infinity
    }

    public static bool IsInteger(Number value)
    {
        return value.Value == Math.Truncate(value.Value);
    }

    public static bool IsNaN(Number value)
    {
        return false; // Decimal values cannot be NaN
    }

    public static bool IsNegative(Number value)
    {
        return value.Value < 0;
    }

    public static bool IsNegativeInfinity(Number value)
    {
        return false; // Decimal values cannot be negative infinity
    }

    public static bool IsNormal(Number value)
    {
        return !IsZero(value); // For decimal, normal means non-zero
    }

    public static bool IsOddInteger(Number value)
    {
        return IsInteger(value) && (long)value.Value % 2 != 0;
    }

    public static bool IsPositive(Number value)
    {
        return value.Value > 0;
    }

    public static bool IsPositiveInfinity(Number value)
    {
        return false; // Decimal values cannot be positive infinity
    }

    public static bool IsRealNumber(Number value)
    {
        return true; // Our Number class represents real numbers only
    }

    public static bool IsSubnormal(Number value)
    {
        return false; // Decimal values are not subnormal
    }

    public static bool IsZero(Number value)
    {
        return value.Value == 0;
    }

    // Magnitude methods
    public static Number MaxMagnitude(Number x, Number y)
    {
        var absX = Math.Abs(x.Value);
        var absY = Math.Abs(y.Value);
        return absX >= absY ? x : y;
    }

    public static Number MaxMagnitudeNumber(Number x, Number y)
    {
        return MaxMagnitude(x, y); // Same as MaxMagnitude since we don't have NaN
    }

    public static Number MinMagnitude(Number x, Number y)
    {
        var absX = Math.Abs(x.Value);
        var absY = Math.Abs(y.Value);
        return absX <= absY ? x : y;
    }

    public static Number MinMagnitudeNumber(Number x, Number y)
    {
        return MinMagnitude(x, y); // Same as MinMagnitude since we don't have NaN
    }

    // Parsing methods
    public static Number Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
    {
        return new Number(decimal.Parse(s, style, provider));
    }

    public static Number Parse(string s, NumberStyles style, IFormatProvider? provider)
    {
        return new Number(decimal.Parse(s, style, provider));
    }

    public static Number Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
    {
        return new Number(decimal.Parse(s, provider));
    }

    public static Number Parse(string s, IFormatProvider? provider)
    {
        return new Number(decimal.Parse(s, provider));
    }

    public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out Number result)
    {
        if (decimal.TryParse(s, style, provider, out var value))
        {
            result = new Number(value);
            return true;
        }
        result = null;
        return false;
    }

    public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out Number result)
    {
        if (decimal.TryParse(s, style, provider, out var value))
        {
            result = new Number(value);
            return true;
        }
        result = null;
        return false;
    }

    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Number result)
    {
        if (decimal.TryParse(s, provider, out var value))
        {
            result = new Number(value);
            return true;
        }
        result = null;
        return false;
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Number result)
    {
        if (decimal.TryParse(s, provider, out var value))
        {
            result = new Number(value);
            return true;
        }
        result = null;
        return false;
    }

    // Conversion methods
    public static bool TryConvertFromChecked<TOther>(TOther value, [MaybeNullWhen(false)] out Number result) where TOther : INumberBase<TOther>
    {
        if (typeof(TOther) == typeof(decimal))
        {
            result = new Number((decimal)(object)value);
            return true;
        }
        if (typeof(TOther) == typeof(int))
        {
            result = new Number((int)(object)value);
            return true;
        }
        if (typeof(TOther) == typeof(double))
        {
            try
            {
                result = new Number((decimal)(double)(object)value);
                return true;
            }
            catch (OverflowException)
            {
                result = null;
                return false;
            }
        }
        if (typeof(TOther) == typeof(float))
        {
            try
            {
                result = new Number((decimal)(float)(object)value);
                return true;
            }
            catch (OverflowException)
            {
                result = null;
                return false;
            }
        }
        if (typeof(TOther) == typeof(long))
        {
            try
            {
                result = new Number((decimal)(long)(object)value);
                return true;
            }
            catch (OverflowException)
            {
                result = null;
                return false;
            }
        }
        result = null;
        return false;
    }

    public static bool TryConvertFromSaturating<TOther>(TOther value, [MaybeNullWhen(false)] out Number result) where TOther : INumberBase<TOther>
    {
        if (typeof(TOther) == typeof(decimal))
        {
            result = new Number((decimal)(object)value);
            return true;
        }
        if (typeof(TOther) == typeof(int))
        {
            result = new Number((int)(object)value);
            return true;
        }
        if (typeof(TOther) == typeof(double))
        {
            var doubleValue = (double)(object)value;
            if (doubleValue > (double)decimal.MaxValue)
            {
                result = new Number(decimal.MaxValue);
                return true;
            }
            if (doubleValue < (double)decimal.MinValue)
            {
                result = new Number(decimal.MinValue);
                return true;
            }
            try
            {
                result = new Number((decimal)doubleValue);
                return true;
            }
            catch (OverflowException)
            {
                result = null;
                return false;
            }
        }
        if (typeof(TOther) == typeof(float))
        {
            var floatValue = (float)(object)value;
            if (floatValue > (float)decimal.MaxValue)
            {
                result = new Number(decimal.MaxValue);
                return true;
            }
            if (floatValue < (float)decimal.MinValue)
            {
                result = new Number(decimal.MinValue);
                return true;
            }
            try
            {
                result = new Number((decimal)floatValue);
                return true;
            }
            catch (OverflowException)
            {
                result = null;
                return false;
            }
        }
        if (typeof(TOther) == typeof(long))
        {
            try
            {
                result = new Number((decimal)(long)(object)value);
                return true;
            }
            catch (OverflowException)
            {
                result = null;
                return false;
            }
        }
        result = null;
        return false;
    }

    public static bool TryConvertFromTruncating<TOther>(TOther value, [MaybeNullWhen(false)] out Number result) where TOther : INumberBase<TOther>
    {
        if (typeof(TOther) == typeof(decimal))
        {
            result = new Number((decimal)(object)value);
            return true;
        }
        if (typeof(TOther) == typeof(int))
        {
            result = new Number((int)(object)value);
            return true;
        }
        if (typeof(TOther) == typeof(double))
        {
            var doubleValue = (double)(object)value;
            try
            {
                result = new Number((decimal)Math.Truncate(doubleValue));
                return true;
            }
            catch (OverflowException)
            {
                result = null;
                return false;
            }
        }
        if (typeof(TOther) == typeof(float))
        {
            var floatValue = (float)(object)value;
            try
            {
                result = new Number((decimal)Math.Truncate(floatValue));
                return true;
            }
            catch (OverflowException)
            {
                result = null;
                return false;
            }
        }
        if (typeof(TOther) == typeof(long))
        {
            try
            {
                result = new Number((decimal)(long)(object)value);
                return true;
            }
            catch (OverflowException)
            {
                result = null;
                return false;
            }
        }
        result = null;
        return false;
    }

    public static bool TryConvertToChecked<TOther>(Number value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
    {
        if (typeof(TOther) == typeof(decimal))
        {
            result = (TOther)(object)value.Value;
            return true;
        }
        if (typeof(TOther) == typeof(int))
        {
            try
            {
                result = (TOther)(object)(int)value.Value;
                return true;
            }
            catch (OverflowException)
            {
                result = default;
                return false;
            }
        }
        if (typeof(TOther) == typeof(double))
        {
            result = (TOther)(object)(double)value.Value;
            return true;
        }
        if (typeof(TOther) == typeof(float))
        {
            result = (TOther)(object)(float)value.Value;
            return true;
        }
        if (typeof(TOther) == typeof(long))
        {
            try
            {
                result = (TOther)(object)(long)value.Value;
                return true;
            }
            catch (OverflowException)
            {
                result = default;
                return false;
            }
        }
        result = default;
        return false;
    }

    public static bool TryConvertToSaturating<TOther>(Number value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
    {
        if (typeof(TOther) == typeof(decimal))
        {
            result = (TOther)(object)value.Value;
            return true;
        }
        if (typeof(TOther) == typeof(int))
        {
            if (value.Value > int.MaxValue)
            {
                result = (TOther)(object)int.MaxValue;
                return true;
            }
            if (value.Value < int.MinValue)
            {
                result = (TOther)(object)int.MinValue;
                return true;
            }
            result = (TOther)(object)(int)value.Value;
            return true;
        }
        if (typeof(TOther) == typeof(double))
        {
            result = (TOther)(object)(double)value.Value;
            return true;
        }
        if (typeof(TOther) == typeof(float))
        {
            result = (TOther)(object)(float)value.Value;
            return true;
        }
        if (typeof(TOther) == typeof(long))
        {
            if (value.Value > long.MaxValue)
            {
                result = (TOther)(object)long.MaxValue;
                return true;
            }
            if (value.Value < long.MinValue)
            {
                result = (TOther)(object)long.MinValue;
                return true;
            }
            result = (TOther)(object)(long)value.Value;
            return true;
        }
        result = default;
        return false;
    }

    public static bool TryConvertToTruncating<TOther>(Number value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
    {
        if (typeof(TOther) == typeof(decimal))
        {
            result = (TOther)(object)Math.Truncate(value.Value);
            return true;
        }
        if (typeof(TOther) == typeof(int))
        {
            result = (TOther)(object)(int)Math.Truncate(value.Value);
            return true;
        }
        if (typeof(TOther) == typeof(double))
        {
            result = (TOther)(object)Math.Truncate((double)value.Value);
            return true;
        }
        if (typeof(TOther) == typeof(float))
        {
            result = (TOther)(object)(float)Math.Truncate((double)value.Value);
            return true;
        }
        if (typeof(TOther) == typeof(long))
        {
            result = (TOther)(object)(long)Math.Truncate(value.Value);
            return true;
        }
        result = default;
        return false;
    }

    // Formatting methods
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        return Value.TryFormat(destination, out charsWritten, format, provider);
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        return Value.ToString(format, formatProvider);
    }

    // Comparison operators
    public static bool operator >(Number left, Number right)
    {
        return left.Value > right.Value;
    }

    public static bool operator >=(Number left, Number right)
    {
        return left.Value >= right.Value;
    }

    public static bool operator <(Number left, Number right)
    {
        return left.Value < right.Value;
    }

    public static bool operator <=(Number left, Number right)
    {
        return left.Value <= right.Value;
    }

    // Arithmetic operators
    public static Number operator %(Number left, Number right)
    {
        var result = left.Value % right.Value;
        var decimals = Math.Max(left.Decimals, right.Decimals);
        var rounding = left.Rounding != default ? left.Rounding : right.Rounding;
        return new Number(result, decimals, rounding);
    }

    public static Number operator +(Number left, Number right)
    {
        var result = left.Value + right.Value;
        var decimals = Math.Max(left.Decimals, right.Decimals);
        var rounding = left.Rounding != default ? left.Rounding : right.Rounding;
        return new Number(result, decimals, rounding);
    }

    public static Number operator --(Number value)
    {
        return new Number(value.Value - 1, value.Decimals, value.Rounding);
    }

    public static Number operator /(Number left, Number right)
    {
        var result = left.Value / right.Value;
        var decimals = Math.Max(left.Decimals, right.Decimals);
        var rounding = left.Rounding != default ? left.Rounding : right.Rounding;
        return new Number(result, decimals, rounding);
    }

    public static Number operator ++(Number value)
    {
        return new Number(value.Value + 1, value.Decimals, value.Rounding);
    }

    public static Number operator *(Number left, Number right)
    {
        var result = left.Value * right.Value;
        var decimals = Math.Max(left.Decimals, right.Decimals);
        var rounding = left.Rounding != default ? left.Rounding : right.Rounding;
        return new Number(result, decimals, rounding);
    }

    public static Number operator -(Number left, Number right)
    {
        var result = left.Value - right.Value;
        var decimals = Math.Max(left.Decimals, right.Decimals);
        var rounding = left.Rounding != default ? left.Rounding : right.Rounding;
        return new Number(result, decimals, rounding);
    }

    public static Number operator -(Number value)
    {
        return new Number(-value.Value, value.Decimals, value.Rounding);
    }

    public static Number operator +(Number value)
    {
        return value;
    }
}
