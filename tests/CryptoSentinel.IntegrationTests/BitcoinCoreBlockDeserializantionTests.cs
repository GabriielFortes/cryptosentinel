using CryptoSentinel.Domain.Entities;
using CryptoSentinel.Infrastructure.BitcoinCore.DTOs;
using System.Text.Json;
using Xunit.Sdk;

namespace BitcoinCoreBlockDeserializationTests
{
    public class BitcoinCoreBlockDeserializationTests
    {
        public static BitcoinCoreBlockDto DeserializeBlock()
        {

            string path = Path.Combine(
                AppContext.BaseDirectory,
                "data",
                "blockExample.json");

            string json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<BitcoinCoreBlockDto>(json)
                ?? throw new InvalidOperationException("Failed to deserialize block.");
        }

        [Fact]
        public void Should_DeserializeBlockJson()
        {

            var block = DeserializeBlock();

            Assert.NotNull(block);
        }

        [Fact]
        public void Should_PreserveHeight()
        {
            var block = DeserializeBlock();

            Assert.Equal(102, block.Height);
        }

        [Fact]
        public void Should_PreserveHash()
        {
            var block = DeserializeBlock();

            Assert.Equal("6b1f3c0e9a7d4a52c8e1f0b3d96a2e47f5c8d1a0b9e3724c6d5f8a1b2c3d4e5f", block.Hash);
        }

        [Fact]
        public void Should_DeserializeTransactions()
        {
            var block = DeserializeBlock();

            Assert.Equal(3, block.Transactions.Count());
        }

        [Fact]
        public void Should_DeserializeCoinbaseInput()
        {
            var block = DeserializeBlock();

            var coinbaseTransaction = block.Transactions
                .FirstOrDefault(t => t.Inputs.Any(i => i.Coinbase is not null));

            Assert.NotNull(coinbaseTransaction);

            Assert.Contains(
                coinbaseTransaction.Inputs,
                input => input.Coinbase is not null);
        }

        [Fact]
        public void Should_DeserializeOutputs()
        {
            var block = DeserializeBlock();

            var outputsTransaction = block.Transactions
                .First(t => t.Outputs is not null);

            Assert.Contains(
                outputsTransaction.Outputs,
                output => output.Value == 50.00002980m);
        }

        [Fact]
        public void Should_DeserializePreviousOutputReference()
        {
            var block = DeserializeBlock();

            var transaction = block.Transactions
                .First(t => t.TxId == "e7f1a4b8c2d6039e5a1b7c4d8f2e6a0b3c9d5f1e7a4b8c2d6039e5a1b7c4d8f2");
            
            var input = transaction.Inputs.First();

            Assert.Equal("0286877b00e134025216ea8128aaee0a2b1a019eddb8a69898847fbc170b9783", input.PreviousTxId);
            Assert.Equal(0, input.PreviousOutputIndex);
        }

        [Fact]
        public void Should_HandleMissingPreviousOutput()
        {
            var block = DeserializeBlock();

            var transaction = block.Transactions
                .First(t => t.TxId == "c41a7e2f9b3d5806e1f4a7b2c9d0e3f6a8b1c4d7e0f3a6b9c2d5e8f1a4b7c0d3");
        
            var input = transaction.Inputs.First();

            Assert.Null(input.PreviousOutput);
        }

        [Fact]
        public void Should_DeserializePreviousOutput()
        {
            var block = DeserializeBlock();

            var transaction = block.Transactions
                .First(t => t.TxId == "f2a6b0c4d8e1357a9b3c7d1e5f9a2b6c0d4e8f1a3b7c5d9e2f6a0b4c8d1e5f39");
        
            var input = transaction.Inputs.First();

            Assert.NotNull(input.PreviousOutput);
        }

        [Fact]
        public void Should_DeserializeGeneratedTrue()
        {
            var block = DeserializeBlock();

            var transaction = block.Transactions
                .First(t => t.TxId == "e7f1a4b8c2d6039e5a1b7c4d8f2e6a0b3c9d5f1e7a4b8c2d6039e5a1b7c4d8f2");

            var input = transaction.Inputs.First();

            var previosOutput = input.PreviousOutput;

            Assert.NotNull(previosOutput);
            Assert.True(previosOutput.Generated);
        }

        [Fact]
        public void Should_DeserializeGeneratedFalse()
        {
            var block = DeserializeBlock();

            var transaction = block.Transactions
                .First(t => t.TxId == "f2a6b0c4d8e1357a9b3c7d1e5f9a2b6c0d4e8f1a3b7c5d9e2f6a0b4c8d1e5f39");

            var input = transaction.Inputs.First();

            var previosOutput = input.PreviousOutput;

            Assert.NotNull(previosOutput);
            Assert.False(previosOutput.Generated);
        }

        [Fact]
        public void Should_PreserveDecimal()
        {
            var block = DeserializeBlock();

            var transaction = block.Transactions
                .First(t => t.TxId == "f2a6b0c4d8e1357a9b3c7d1e5f9a2b6c0d4e8f1a3b7c5d9e2f6a0b4c8d1e5f39");

            var output = transaction.Outputs.First(o => o.Index == 1);

            Assert.Equal(43.99997020m, output.Value);
        }
    }
}