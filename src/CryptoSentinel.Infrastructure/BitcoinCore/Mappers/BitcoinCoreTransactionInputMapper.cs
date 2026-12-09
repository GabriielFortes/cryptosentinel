using CryptoSentinel.Domain.Entities;
using CryptoSentinel.Domain.ValueObjects;
using CryptoSentinel.Infrastructure.BitcoinCore.DTOs;

namespace CryptoSentinel.Infrastructure.BitcoinCore.Mappers
{
    public class BitcoinCoreTransactionInputMapper
    {
        private readonly BitcoinCoreTransactionPreviousOutputMapper _previousOutputMapper = new();

        public TransactionInput Map(BitcoinCoreTransactionInputDto inputDto)
        {
            ArgumentNullException.ThrowIfNull(inputDto);

            if (inputDto.Coinbase is not null)
            {
                return new TransactionInput(
                    null,
                    null,
                    null,
                    true,
                    inputDto.Sequence
                );
            }

            if (inputDto.PreviousOutputIndex is null)
                throw new ArgumentException("Previous output index is required.");

            if (inputDto.PreviousOutput is null)
                throw new ArgumentException("Previous transaction ID is required.");

            if (inputDto.PreviousTxId is null)
                throw new ArgumentException("Previous transactionId is required.");

            TxId txId = new(inputDto.PreviousTxId);

            PreviousOutput? previousOutput =
                inputDto.PreviousOutput is null
                    ? null
                    : _previousOutputMapper.Map(inputDto.PreviousOutput);

            return new TransactionInput(
                txId,
                inputDto.PreviousOutputIndex,
                previousOutput,
                false,
                inputDto.Sequence
            );
        }
    }    
}
