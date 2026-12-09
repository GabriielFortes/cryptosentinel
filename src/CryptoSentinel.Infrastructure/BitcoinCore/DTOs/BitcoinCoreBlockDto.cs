using System.Text.Json.Serialization;

namespace CryptoSentinel.Infrastructure.BitcoinCore.DTOs;

public class BitcoinCoreBlockDto
{
    [JsonPropertyName("hash")]
    public string Hash { get; set; }

    [JsonPropertyName("previousblockhash")]
    public string? PreviousBlockHash { get; set; } 

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("time")]
    public long Timestamp { get; set;}

    [JsonPropertyName("tx")]
    public IEnumerable<BitcoinCoreTransactionDto> Transactions { get; set; } = [];

}