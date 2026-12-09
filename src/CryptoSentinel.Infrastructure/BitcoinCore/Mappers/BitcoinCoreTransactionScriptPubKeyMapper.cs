using CryptoSentinel.Domain.ValueObjects;
using CryptoSentinel.Infrastructure.BitcoinCore.DTOs;

namespace CryptoSentinel.Infrastructure.BitcoinCore.Mappers
{
    public class BitcoinCoreTransactionScriptPubKeyMapper
    {
        public ScriptPubKey Map(BitcoinCoreTransactionScriptPubKeyDto scriptPubKey)
        {
            ArgumentNullException.ThrowIfNull(scriptPubKey);

            return new ScriptPubKey(
                scriptPubKey.Hex,
                scriptPubKey.Address,
                scriptPubKey.Type
            );

        }
    }
}