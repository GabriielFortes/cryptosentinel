using CryptoSentinel.Domain.Entities;
using CryptoSentinel.Domain.ValueObjects;
using CryptoSentinel.Infrastructure.BitcoinCore.DTOs;


namespace CryptoSentinel.Infrastructure.BitcoinCore.Mappers
{
    public class BitcoinCoreBlockMapper
    {
        private readonly BitcoinCoreTransactionMapper _transactionMapper;

        public BitcoinCoreBlockMapper(
            BitcoinCoreTransactionMapper transactionMapper
        )
        {
            _transactionMapper = transactionMapper;
        }


        public Block Map(BitcoinCoreBlockDto blockDto)
        {
            ArgumentNullException.ThrowIfNull(blockDto);
            
            BlockHash blockHash = new BlockHash(blockDto.Hash);
            BlockHash? previousBlockHash = blockDto.PreviousBlockHash is null
                ? null
                : new BlockHash(blockDto.PreviousBlockHash);

            List<Transaction> transactions = blockDto.Transactions
                .Select(_transactionMapper.Map)
                .ToList();

            return new Block(
                blockHash,
                previousBlockHash,
                blockDto.Height,
                DateTimeOffset.FromUnixTimeSeconds(blockDto.Timestamp),
                transactions
            );
        }
    }
}