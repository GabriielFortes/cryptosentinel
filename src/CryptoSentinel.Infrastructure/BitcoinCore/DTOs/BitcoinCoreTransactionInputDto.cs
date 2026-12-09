using System.Text.Json.Serialization;

namespace CryptoSentinel.Infrastructure.BitcoinCore.DTOs;

//vin
public class BitcoinCoreTransactionInputDto
{
    [JsonPropertyName("txid")]
    public string? PreviousTxId { get; set; }

    [JsonPropertyName("vout")]
    public int? PreviousOutputIndex { get; set; }

    [JsonPropertyName("prevout")]
    public BitcoinCoreTransactionPreviousOutputDto? PreviousOutput { get; set; }
    
    [JsonPropertyName("coinbase")]
    public string? Coinbase { get; set; }
    
    [JsonPropertyName("sequence")]
    public uint Sequence { get; set; }
}