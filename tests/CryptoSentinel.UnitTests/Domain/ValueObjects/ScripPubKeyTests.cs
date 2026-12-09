using CryptoSentinel.Domain.ValueObjects;
using Xunit;

namespace ScriptPubKeyTests
{
    public class ScriptPubKeyTests()
    {
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("1")]
        [InlineData("123")]
        [InlineData("12xz")]
        [InlineData("zz9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153")]  // no-hex
        [InlineData("  zz9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db381")]  // Initial space
        public void Hex_ShouldThrow_WhenValueIsInvalid(string? hex)
        {   
            Assert.Throws<ArgumentException>(() => new ScriptPubKey(hex!, "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2"));
        }

        [Theory]
        [InlineData(null!)]
        public void Hex_ShouldThrow_WhenValueIsNull(string? hex)
        {   
            Assert.Throws<ArgumentNullException>(() => new ScriptPubKey(hex!, "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2"));
        }


        [Theory]
        [InlineData("51")]
        [InlineData("0014aabb")]
        [InlineData("76A914001122")]
        public void Hex_ShouldAccept_WhenValueIsValid(string hex)
        {
            var script = new ScriptPubKey(hex, "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            Assert.NotNull(script);
        }

        [Fact]
        public void Hex_ShouldNormalizeToLowerCase()
        {
            var script = new ScriptPubKey("76A914AABB", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            Assert.Equal("76a914aabb", script.Hex);
        }

    }
    public class ScriptPubKeyAddressTests
    {
        private const string ValidHex = "0014addfee74375ed187a64fbf29f663fb5488e0d958";

        [Fact]
        public void Address_ShouldBeNull_WhenNotProvided()
        {
            var script = new ScriptPubKey(ValidHex);

            Assert.Null(script.Address);
        }

        [Fact]
        public void Address_ShouldAcceptNull_WhenExplicitlyProvided()
        {
            var script = new ScriptPubKey(ValidHex, address: null);

            Assert.Null(script.Address);
        }

        [Theory]
        [InlineData("bcrt1q4h07uaphtmgc0fj0hu5lvclm2jywpk2c43g7s7")]  // regtest bech32
        [InlineData("bc1qar0srrr7xfkvy5l643lydnw9re59gtzzwf5mdq")]    // mainnet bech32
        [InlineData("1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2")]            // mainnet legacy
        [InlineData("3J98t1WpEZ73CNmQviecrnyiWrnqRhWNLy")]            // mainnet P2SH
        public void Address_ShouldStoreValue_WhenProvided(string address)
        {
            var script = new ScriptPubKey(ValidHex, address);

            Assert.Equal(address, script.Address);
        }

        [Fact]
        public void Address_ShouldNotBeNormalizedToLowerCase()
        {
            // Base58 addresses são case-sensitive; o valor deve ser preservado.
            const string address = "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2";

            var script = new ScriptPubKey(ValidHex, address);

            Assert.Equal(address, script.Address);
        }
    }

    public class ScriptPubKeyTypeTests
    {
        private const string ValidHex = "0014addfee74375ed187a64fbf29f663fb5488e0d958";

        [Fact]
        public void Type_ShouldDefaultToUnknown_WhenNotProvided()
        {
            var script = new ScriptPubKey(ValidHex);

            Assert.Equal("unknown", script.Type);
        }

        [Fact]
        public void Type_ShouldThrowArgumentNullException_WhenNull()
        {
            Assert.Throws<ArgumentNullException>(
                () => new ScriptPubKey(ValidHex, type: null!));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\n")]
        public void Type_ShouldThrowArgumentException_WhenEmptyOrWhitespace(string type)
        {
            Assert.Throws<ArgumentException>(
                () => new ScriptPubKey(ValidHex, type: type));
        }

        [Theory]
        [InlineData("witness_v0_keyhash")]
        [InlineData("witness_v0_scripthash")]
        [InlineData("witness_v1_taproot")]
        [InlineData("pubkeyhash")]
        [InlineData("scripthash")]
        [InlineData("nulldata")]
        public void Type_ShouldAccept_WhenValueIsValid(string type)
        {
            var script = new ScriptPubKey(ValidHex, type: type);

            Assert.Equal(type, script.Type);
        }

        [Theory]
        [InlineData("WITNESS_V0_KEYHASH", "witness_v0_keyhash")]
        [InlineData("Witness_V1_Taproot", "witness_v1_taproot")]
        [InlineData("PubKeyHash", "pubkeyhash")]
        public void Type_ShouldNormalizeToLowerCase(string input, string expected)
        {
            var script = new ScriptPubKey(ValidHex, type: input);

            Assert.Equal(expected, script.Type);
        }

        [Fact]
        public void Type_ShouldNotTrimSurroundingWhitespace()
        {
            var script = new ScriptPubKey(ValidHex, type: " pubkeyhash ");

            Assert.Equal(" pubkeyhash ", script.Type);
        }

        [Fact]
        public void Type_ShouldAcceptUnkownFutureTypes()
        {
            var script = new ScriptPubKey(ValidHex, type: "future_script_type");

            Assert.Equal("future_script_type", script.Type);
        }
    }
}