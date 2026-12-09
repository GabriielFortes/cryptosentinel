using CryptoSentinel.Domain.Entities;
using CryptoSentinel.Domain.ValueObjects;
using CryptoSentinel.Infrastructure.BitcoinCore.DTOs;

namespace CryptoSentinel.Infrastructure.BitcoinCore.Mappers
{
    public class BitcoinCoreTransactionMapper
    {
        private readonly BitcoinCoreTransactionInputMapper _inputMapper;
        private readonly BitcoinCoreTransactionOutputMapper _outputMapper;

        public BitcoinCoreTransactionMapper(
            BitcoinCoreTransactionInputMapper inputMapper,
            BitcoinCoreTransactionOutputMapper outputMapper
        )
        {
            _inputMapper = inputMapper;
            _outputMapper = outputMapper;
        }

        public Transaction Map(BitcoinCoreTransactionDto transactionDto)
        {
            ArgumentNullException.ThrowIfNull(transactionDto);

            TxId txId = new TxId(transactionDto.TxId);
            WtxId wtxId = new WtxId(transactionDto.WtxId);

            List<TransactionInput> inputs = transactionDto.Inputs
                .Select(_inputMapper.Map)
                    .ToList();

            List<TransactionOutput> outputs = transactionDto.Outputs
                .Select(outputDto => _outputMapper.Map(txId, outputDto)) 
                    .ToList();

            Satoshi? fee = transactionDto.Fee.HasValue
                ? Satoshi.FromBitcoin(transactionDto.Fee.Value)
                : null;

            BlockHash? blockHash = transactionDto.BlockHash is not null
                ? new BlockHash(transactionDto.BlockHash)
                : null;

            return new Transaction(
                txId,
                wtxId,
                inputs,
                outputs,
                fee,
                blockHash
            );
        }
    }
}