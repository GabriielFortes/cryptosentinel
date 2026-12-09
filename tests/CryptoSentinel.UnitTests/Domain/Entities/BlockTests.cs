using CryptoSentinel.Domain.Entities;
using CryptoSentinel.Domain.ValueObjects;

namespace BlockTests
{

    public class BlockTests
    {
        public static Transaction CreateValidTransaction(TxId txId, WtxId wtxId, long valueIn, long valueOut)
        {
            //Previous
            TransactionInput transactionInput = new TransactionInput(
                new TxId("4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b"),
                1,
                new PreviousOutput(new Satoshi(valueIn), false),
                false,
                4294967293
            );

            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            TransactionOutput transactionOutput = new TransactionOutput(
                txId,
                1,
                new Satoshi(valueOut),
                scriptPubKey
            );

            IEnumerable<TransactionInput> transactionInputs = new[] { transactionInput };
            IEnumerable<TransactionOutput> transactionOutputs = new[] { transactionOutput };

            Transaction transaction = new Transaction(
                txId,
                wtxId,
                transactionInputs,
                transactionOutputs,
                null,
                null
            );

            return transaction;
        }

        [Fact]
        public void Constructor_ShouldPreserveBlockHash()
        {
            IEnumerable<Transaction> transactions = new[] { 
                CreateValidTransaction(
                    new TxId ("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"), 
                    new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5"),
                    2_000, 
                    100),
                };    

            BlockHash blockHash = new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");

            Block block = new Block(
                blockHash,
                null,
                0,
                DateTimeOffset.Now,
                transactions
            );

            Assert.Equal(blockHash, block.Hash);
        }

        [Fact]
        public void Constructor_ShouldAllowGenesisBlock()
        {
            IEnumerable<Transaction> transactions = new[] { 
                CreateValidTransaction(
                    new TxId ("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"), 
                    new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5"),
                    2_000, 
                    100),
                };    

            Block block = new Block(
                new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                null,
                0,
                DateTimeOffset.Now,
                transactions
            );

            Assert.Equal(0, block.Height);
        }

        [Fact]
        public void Constructor_ShouldPreservePreviousBlockHash()
        {
            IEnumerable<Transaction> transactions = new[] { 
                CreateValidTransaction(
                    new TxId ("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"), 
                    new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5"),
                    2_000, 
                    100),
                };    
                
            BlockHash previousBlockHash = new BlockHash("4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b");

            Block block = new Block(
                new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                previousBlockHash,
                1,
                DateTimeOffset.Now,
                transactions
            );

            Assert.Equal(previousBlockHash, block.PreviousBlockHash);
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenHeightIsNegative()
        {
            IEnumerable<Transaction> transactions = new[] { 
                CreateValidTransaction(
                    new TxId ("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"), 
                    new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5"), 
                    2_000, 
                    100),
                };    

            BlockHash blockHash = new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");

            Assert.Throws<ArgumentOutOfRangeException>(() => new Block(
                blockHash,
                null,
                -1,
                DateTimeOffset.Now,
                transactions
            ));
            
        } 

        [Fact]
        public void Constructor_ShouldThrow_WhenTimestampIsDefault()
        {
            IEnumerable<Transaction> transactions = new[] { 
                CreateValidTransaction(
                    new TxId ("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"), 
                    new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5"),
                    2_000, 
                    100),
                };    


            BlockHash blockHash = new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");

            Assert.Throws<ArgumentException>(() => new Block(
                blockHash,
                null,
                0,
                default,
                transactions
            ));
            
        }  

        [Fact]
        public void Constructor_ShouldPreserveTimestamp()
        {
            IEnumerable<Transaction> transactions = new[] { 
                CreateValidTransaction(
                    new TxId ("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"), 
                    new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5"),
                    2_000, 
                    100),
                };    


            BlockHash blockHash = new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");

            DateTimeOffset timestamp = DateTimeOffset.Now;

            Block block = new Block(
                blockHash,
                null,
                0,
                timestamp,
                transactions
            );

            Assert.Equal(timestamp, block.Timestamp);
            
        }    
        
        [Fact]
        public void Constructor_ShouldThrow_WhenTransactionsAreNull()
        {
            IEnumerable<Transaction> transactions = null!;
            BlockHash blockHash = new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");

            Assert.Throws<ArgumentNullException>(() => new Block(
                blockHash,
                null,
                1,
                DateTimeOffset.Now,
                transactions
            ));
            
        } 

        [Fact]
        public void Constructor_ShouldThrow_WhenTransactionsAreEmpty()
        {
            IEnumerable<Transaction> transactions = [];
            BlockHash blockHash = new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");

            Assert.Throws<ArgumentException>(() => new Block(
                blockHash,
                null,
                1,
                DateTimeOffset.Now,
                transactions
            ));
            
        } 

        [Fact]
        public void Constructor_ShouldThrow_WhenTransactionsItemIsNull()
        {
            IEnumerable<Transaction> transactions = new[] { 
                CreateValidTransaction(
                    new TxId ("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"), 
                    new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5"),
                    2_000, 
                    100),
                null!
                };    
            BlockHash blockHash = new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");

            Assert.Throws<ArgumentException>(() => new Block(
                blockHash,
                null,
                1,
                DateTimeOffset.Now,
                transactions
            ));
            
        }    

        [Fact]
        public void Constructor_ShouldPreserveTransactionsOrder()
        {
            TxId txId1 = new TxId ("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            TxId txId2 = new TxId ("2675af0932aae2cba4daae3af28d28f5f49bf26d96f929ef55e4888bd43dbe3e");

            IEnumerable<Transaction> transactions = new[] { 
                CreateValidTransaction(
                    txId1,
                    new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5"),
                    2_000, 
                    100),
                CreateValidTransaction(
                    txId2,
                    new WtxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"),
                    2_000, 
                    100),
                };

            BlockHash blockHash = new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");

            Block block = new Block(
                blockHash,
                null,
                0,
                DateTimeOffset.Now,
                transactions
            );

            Assert.Collection(
                block.Transactions,
                tx => Assert.Equal(txId1, tx.TxId),
                tx => Assert.Equal(txId2, tx.TxId)
            );
        }

        [Fact]
        public void Constructor_ShouldCopyTransactionCollection()
        {
            TxId txId1 = new TxId ("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            TxId txId2 = new TxId ("2675af0932aae2cba4daae3af28d28f5f49bf26d96f929ef55e4888bd43dbe3e");

            List<Transaction> transactions = new() { 
                CreateValidTransaction(
                    txId1,
                    new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5"),
                    2_000, 
                    100),
                CreateValidTransaction(
                    txId2,
                    new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5"),
                    2_000, 
                    100),
                };

            BlockHash blockHash = new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");

            Block block = new Block(
                blockHash,
                null,
                0,
                DateTimeOffset.Now,
                transactions
            );

            transactions.Clear();

            Assert.Equal(2, block.Transactions.Count);
        }    

        [Fact]
        public void Transactions_CannotBeModifiedThroughExposedCollection()
        {
            TxId txId1 = new TxId ("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            TxId txId2 = new TxId ("2675af0932aae2cba4daae3af28d28f5f49bf26d96f929ef55e4888bd43dbe3e");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");

            IEnumerable<Transaction> transactions = new[] { 
                CreateValidTransaction(
                    txId1,
                    wtxId,
                    2_000, 
                    100),
                CreateValidTransaction(
                    txId2,
                    wtxId,
                    2_000, 
                    100),
                };

            var transaction3 = CreateValidTransaction(txId2, wtxId, 2_000, 100);

            BlockHash blockHash = new BlockHash("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153");

            Block block = new Block(
                blockHash,
                null,
                0,
                DateTimeOffset.Now,
                transactions
            );

            var transactionsList = (IList<Transaction>) block.Transactions;

            Assert.Throws<NotSupportedException>(() => transactionsList.Add(transaction3));
            Assert.Throws<NotSupportedException>(() => transactionsList.RemoveAt(0));
            Assert.Throws<NotSupportedException>(() => transactionsList.Clear());
            Assert.Throws<NotSupportedException>(() => transactionsList[0] = transaction3);
        }    
    }
}