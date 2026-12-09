using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace CryptoSentinel.Domain.ValueObjects;

public sealed record TxId
{
    public string Value { get; }

    public TxId(string value)
    {

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("TXID não pode ser vazio.", nameof(value));

        if (!Regex.IsMatch(value, "^[0-9a-fA-F]{64}$"))
            throw new ArgumentException("TxId inválido.", nameof(value));
        
        Value = value.ToLowerInvariant();

    }

    public override string ToString() => Value;
}