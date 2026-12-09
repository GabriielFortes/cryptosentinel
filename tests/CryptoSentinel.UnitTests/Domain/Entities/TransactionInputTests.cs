using CryptoSentinel.Domain.Entities;
using CryptoSentinel.Domain.ValueObjects;

namespace TransactionInputTests
{
    public class TransactionInputTests
    {
        [Fact]
        public void Constructor_ShouldPreserveTxId()
        {
            TxId expectedTxId = new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");

            TransactionInput transactionInput = new TransactionInput(
                expectedTxId,
                0,
                new PreviousOutput(new Satoshi(2_000_000L), false),
                false,
                4294967293
            );

            Assert.Equal(expectedTxId, transactionInput.PreviousTxId);
        }


        [Fact]
        public void Constructor_ShouldThrow_WhenIndexIsNegative()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new TransactionInput(
                new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                -1,
                new PreviousOutput(new Satoshi(2_000_000L), false),
                false,
                4294967293
            ));
            
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void Constructor_ShouldCreate_WhenIndexIsValid(int value)
        {
            
            TransactionInput transactionInput = new TransactionInput(
                new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                value,
                new PreviousOutput(new Satoshi(2_000_000L), false),
                false,
                4294967293
            );

            Assert.Equal(value, transactionInput.PreviousOutputIndex);
            
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2_100_000_000_000_000L)]
        public void Constructor_ShouldCreate_WhenValueIsValid(long value)
        {
            Satoshi satoshi = new Satoshi(value);
            PreviousOutput previousOutput = new PreviousOutput(satoshi, false);

            TransactionInput transactionInput = new TransactionInput(
                new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                1,
                previousOutput,
                false,
                4294967293
            );

            Assert.Equal(satoshi, transactionInput.PreviousOutput.Value);
            
        }
    }
}