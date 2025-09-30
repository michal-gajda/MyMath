namespace MyMath.Primitives;

public sealed record class Number : INumber<Number>
{
    public Type Type { get; private set; } = typeof(decimal);
    public decimal Value { get; private set; } = default;

    public int Decimals { get; private set; } = 0;
    public MidpointRounding Rounding { get; private set; } = default;

    public Number(decimal value)
    {
        this.Value = value;
        int[] bits = decimal.GetBits(value);
        this.Decimals = (byte)((bits[3] >> 16) & 0x7F);
    }

    public Number(decimal value, int decimals, MidpointRounding rounding = default) : this(value)
    {
        this.Type = value.GetType();
        this.Decimals = decimals;
        this.Rounding = rounding;
    }

    public Number(int value, MidpointRounding rounding = default) : this((decimal)value)
    {
        this.Type = value.GetType();
        this.Rounding = rounding;
    }
}
