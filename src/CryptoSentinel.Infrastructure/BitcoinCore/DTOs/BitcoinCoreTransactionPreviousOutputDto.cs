using System.Text.Json.Serialization;

namespace CryptoSentinel.Infrastructure.BitcoinCore.DTOs;

public class BitcoinCoreTransactionPreviousOutputDto
{
    [JsonPropertyName("value")]
    public decimal Value { get; set; }

    [JsonPropertyName("generated")]
    public bool Generated { get; set; }
}
