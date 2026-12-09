using System.Text.RegularExpressions;

namespace CryptoSentinel.Domain.ValueObjects;

public sealed record BlockHash
{
    public string Value{ get; }

    public BlockHash(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        if (!Regex.IsMatch(value, "^[0-9a-fA-F]{64}$"))
            throw new ArgumentException("Invalid block hash", nameof(value));

        Value = value.ToLowerInvariant();
    }
}

