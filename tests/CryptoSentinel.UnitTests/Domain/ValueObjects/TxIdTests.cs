using System.Text.RegularExpressions;
using CryptoSentinel.Domain.ValueObjects;
using Xunit;

namespace TxIdTest
{
    public class TxIdTest
    {

        private const string ValidTxId = 
            "2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153";

        [Fact]
        public void TxId_ShouldContainOnlyHexCharacters()
        {

            var txId = new TxId(ValidTxId);

            // Assert
            Assert.Matches("^[0-9a-f]{64}$", txId.Value);
        }

        [Theory]
        [InlineData(null!)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("abc")]                                                              // to short
        [InlineData("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db3815")]   // 63 chars
        [InlineData("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db381533")] // 65 chars
        [InlineData("zz9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153")]  // no-hex
        [InlineData("  zz9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db381")]  // Initial space
        public void TxId_ShouldThrow_WhenValueIsInvalid(string? value)
        {
            Assert.Throws<ArgumentException>(() => new TxId(value!));
        }        
         

        [Fact]
        public void TxId_ShouldNormalizeToLowercase()
        {
            var txId = new TxId(
                "2e9FAEEB5120D10BD27002C14c13CACA1AC9e8aeaeb29aba40f48a701db38153");

            Assert.Equal(ValidTxId, txId.Value);
        }


        [Fact]
        public void TxId_ShouldBeEqual_WhenValuesAreEqual()
        {
            // Arrange
            TxId txId_1 = new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");
            TxId txId_2 = new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");
           
            // Act

            // Assert
            Assert.Equal(txId_2, txId_1);
            Assert.True(txId_1 == txId_2);
        }
    }
    

}