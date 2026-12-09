using CryptoSentinel.Domain.Entities;
using CryptoSentinel.Domain.ValueObjects;

namespace TransactionOutputTests
{
    public class TransactionOutputTests()
    {
        [Theory]
        [InlineData(-1)]
        public void Constructor_ShouldThrow_WhenIndexIsNegative(int value)
        {

            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            Assert.Throws<ArgumentOutOfRangeException>(() => new TransactionOutput(
                new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                value,
                new Satoshi(21_032_000),
                scriptPubKey
            ));
            
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void Constructor_ShouldCreate_WhenIndexIsValid(int value)
        {
            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");
    
            TransactionOutput transactionOutput = new TransactionOutput(
                new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                value,
                new Satoshi(value),
                scriptPubKey
            );

            Assert.Equal(value, transactionOutput.Index);
            
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2_100_000_000_000_000L)]
        public void Constructor_ShouldCreate_WhenValueIsValid(long value)
        {
            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            TransactionOutput transactionOutput = new TransactionOutput(
                new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                1,
                new Satoshi(value),
                scriptPubKey
            );

            Assert.Equal(value, transactionOutput.Value.Value);
            
        }


    }
}