
namespace CryptoSentinel.Domain.ValueObjects;

//Value Object
public readonly record struct Satoshi
{
    private const long MaxSatoshis = 2_100_000_000_000_000L;
    private const decimal MaxBitcoins = 21_000_000m;
    public long Value { get; }
    
    public Satoshi(long value)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(
                nameof(value), "Valor menor que 0");

        if (value > MaxSatoshis)
            throw new ArgumentOutOfRangeException(
                nameof(value), "Valor inválido");

        Value = value;
    }

    public static Satoshi FromBitcoin(decimal btc)
    {
        if (btc < 0 || btc > MaxBitcoins)
            throw new ArgumentOutOfRangeException(nameof(btc));

        decimal satoshis = btc * 100_000_000m;

        if (satoshis != decimal.Truncate(satoshis))
            throw new ArgumentException(
                "BTC possui mais de 8 casas decimais.",
                nameof(btc));

        return new Satoshi(decimal.ToInt64(satoshis));
    
    }

    public decimal ToBitcoin()
    {
        return Value / 100_000_000m;
    }
    
    public static Satoshi operator +(Satoshi a, Satoshi b)
    {
        long result = checked(a.Value + b.Value);

        return new Satoshi(result);
    }

    public static Satoshi operator -(Satoshi a,  Satoshi b)
    {

        long result = checked(a.Value - b.Value);

        return new Satoshi(result);

    }
}