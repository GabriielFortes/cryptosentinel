using CryptoSentinel.Domain.Entities;
using CryptoSentinel.Domain.ValueObjects;
using CryptoSentinel.Infrastructure.BitcoinCore.DTOs;


namespace CryptoSentinel.Infrastructure.BitcoinCore.Mappers
{
    public class BitcoinCoreTransactionPreviousOutputMapper
    {
        public PreviousOutput Map(BitcoinCoreTransactionPreviousOutputDto previousOutputDto)
        {
            ArgumentNullException.ThrowIfNull(previousOutputDto);

            Satoshi value = Satoshi.FromBitcoin(previousOutputDto.Value);
            bool generated = previousOutputDto.Generated;

            return new PreviousOutput(value, generated);
        }
    }
}