using System.Diagnostics;
using System.Xml.Serialization;
using CryptoSentinel.Domain.ValueObjects;
using Xunit;

namespace SatoshiTests
{
    public class SatoshiTests
    {
        [Fact]
        public void FromBitcoin_ShouldConvertOneBitcoinToSathoshis()
        {
            // Arrange
            decimal btc = 1m;

            // Act
            Satoshi result = Satoshi.FromBitcoin(btc);

            // Assert
            Assert.Equal(100_000_000L, result.Value);
        }

        [Fact]
        public void ToBitcoin_ShouldConvertOneMillionSatoshisToBitcoin()
        {
            // Arrange
            Satoshi sats = new Satoshi(1_000_000);

            // Act
            decimal btc = sats.ToBitcoin();

            // Assert
            Assert.Equal(0.01m, btc);
        }

        [Fact]
        public void Add_ShouldSumTwoSatoshiValues()
        {
            // Arrange
            Satoshi a = new Satoshi(500);
            Satoshi b = new Satoshi(300);

            // Act
            Satoshi result = a + b;
            
            // Assert
            Assert.Equal(800L, result.Value);
        }

        [Fact]
        public void Add_ShouldSubtractTwoSatoshiValues()
        {
            // Arrange
            Satoshi a = new Satoshi(500);
            Satoshi b = new Satoshi(300);

            // Act
            Satoshi result = a - b;
            
            // Assert
            Assert.Equal(200L, result.Value); 
        }

        [Fact]
        public void Subtract_ShouldThrow_WhenResultIsNegative()
        {
            Satoshi a = new Satoshi(100);
            Satoshi b = new Satoshi(200);

            Assert.Throws<ArgumentOutOfRangeException>(() => a - b);
        }

        [Fact]
        public void Add_ShouldThrow_WhenExceedingBitcoinLimit()
        {
            Satoshi a = new Satoshi(2_100_000_000_000_000L);
            Satoshi b = new Satoshi(1);

            Assert.Throws<ArgumentOutOfRangeException>(() => a + b);
        }

        [Fact]
        public void Equals_ShouldReturnTrue_WhenValuesAreEqual()
        {
            Satoshi a = new Satoshi(500);
            Satoshi b = new Satoshi(500);

            Assert.Equal(a, b);
            Assert.True(a == b);
        }

        [Fact]
        public void Default_ShouldHaveZeroValue()
        {
            Satoshi satoshi = default;

            Assert.Equal(0, satoshi.Value);
        }
    }
} 