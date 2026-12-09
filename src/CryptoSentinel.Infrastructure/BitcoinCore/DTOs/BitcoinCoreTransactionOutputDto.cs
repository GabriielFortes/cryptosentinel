using System.Text.Json.Serialization;

namespace CryptoSentinel.Infrastructure.BitcoinCore.DTOs;

//vout
public class BitcoinCoreTransactionOutputDto
{
    [JsonPropertyName("value")]
    public decimal Value { get; set; }

    [JsonPropertyName("n")]
    public int Index { get; set; }
    
    [JsonPropertyName("scriptPubKey")]
    public BitcoinCoreTransactionScriptPubKeyDto ScriptPubKey { get; set; } = new();
}