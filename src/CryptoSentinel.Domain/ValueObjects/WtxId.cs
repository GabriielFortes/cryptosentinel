using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace CryptoSentinel.Domain.ValueObjects;

public sealed record WtxId
{
    public string Value { get; }

    public WtxId(string value)
    {

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("WtxId não pode ser vazio.", nameof(value));

        if (!Regex.IsMatch(value, "^[0-9a-fA-F]{64}$"))
            throw new ArgumentException("WtxId inválido.", nameof(value));
        
        Value = value.ToLowerInvariant();

    }

    public override string ToString() => Value;
}