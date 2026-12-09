using CryptoSentinel.Domain.Entities;
using CryptoSentinel.Domain.ValueObjects;
using CryptoSentinel.Infrastructure.BitcoinCore.DTOs;
using CryptoSentinel.Infrastructure.BitcoinCore.Mappers;


namespace CryptoSentinel.Infrastructure.BitcoinCore.Mappers
{
    public class BitcoinCoreTransactionOutputMapper
    {
        private readonly BitcoinCoreTransactionScriptPubKeyMapper? 
            _scriptPubKeyMapper = new();

        public TransactionOutput Map(
            TxId txId, 
            BitcoinCoreTransactionOutputDto outputDto)
        {
            ArgumentNullException.ThrowIfNull(outputDto);
            ArgumentNullException.ThrowIfNull(txId);

            ArgumentNullException.ThrowIfNull(outputDto.ScriptPubKey);

            Satoshi value = Satoshi.FromBitcoin(outputDto.Value);

            int index = outputDto.Index;

            ScriptPubKey scriptPubKeyDomain = 
                _scriptPubKeyMapper.Map(outputDto.ScriptPubKey);

            return new TransactionOutput(
                txId, 
                index, 
                value, 
                scriptPubKeyDomain);
        }
    }
}