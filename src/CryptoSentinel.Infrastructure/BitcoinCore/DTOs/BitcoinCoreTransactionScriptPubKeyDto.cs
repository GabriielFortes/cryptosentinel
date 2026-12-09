using System.Text.Json.Serialization;

namespace CryptoSentinel.Infrastructure.BitcoinCore.DTOs;

public class BitcoinCoreTransactionScriptPubKeyDto
{
    [JsonPropertyName("hex")]
    public string Hex { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("type")]
    public string Type { get; set; }
}

