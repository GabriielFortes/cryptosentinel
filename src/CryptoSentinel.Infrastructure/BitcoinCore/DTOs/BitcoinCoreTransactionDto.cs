using System.Text.Json.Serialization;

namespace CryptoSentinel.Infrastructure.BitcoinCore.DTOs;

public class BitcoinCoreTransactionDto
{
    [JsonPropertyName("txid")]
    public string TxId { get; set; } = string.Empty;

    [JsonPropertyName("hash")]
    public string WtxId { get; set; } = string.Empty;
    
    [JsonPropertyName("vin")]
    public IEnumerable<BitcoinCoreTransactionInputDto> Inputs { get; set; } = [];
    
    [JsonPropertyName("vout")]
    public IEnumerable<BitcoinCoreTransactionOutputDto> Outputs { get; set; } = [];
    
    [JsonPropertyName("fee")]
    public decimal? Fee { get; set; }

    [JsonPropertyName("blockhash")]
    public string? BlockHash { get; set; }
}