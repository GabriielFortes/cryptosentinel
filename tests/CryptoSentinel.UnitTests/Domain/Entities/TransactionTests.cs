using CryptoSentinel.Domain.Entities;
using CryptoSentinel.Domain.ValueObjects;

namespace TransactionTests
{
    public class TransactionTests
    {

        public static Transaction CreateValidTransaction(long valueIn, long valueOut)
        {
            TxId txId = new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");
        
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
                new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"),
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

        [Theory]
        [InlineData(100, 101)]  
        [InlineData(100, 200)]
        public void Constructor_ShouldThrow_WhenOutputsExceedInputs(long valueIn, long valueOut)
        {

            Assert.Throws<ArgumentException>(() => CreateValidTransaction(valueIn, valueOut));

        }

        [Fact]
        public void Constructor_ShouldThrow_WhenOutputsContainNull()
        {
            TxId txId = new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");
        

            //Previous
            TransactionInput transactionInput = new TransactionInput(
                new TxId("4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b"),
                1,
                new PreviousOutput(new Satoshi(2_000L), false),
                false,
                4294967293
            );

            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            TransactionOutput transactionOutput1 = new TransactionOutput(
                new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"),
                1,
                new Satoshi(100),
                scriptPubKey
            );

            IEnumerable<TransactionInput> transactionInputs = new[] { transactionInput };
            IEnumerable<TransactionOutput> transactionOutputs = new TransactionOutput[] { transactionOutput1, null! };


            var ex = Assert.Throws<ArgumentException>(() =>
                new Transaction(txId, wtxId, transactionInputs, transactionOutputs, null, null));

            Assert.Equal("transactionOutputs", ex.ParamName);

        }

        [Fact]
        public void Constructor_ShouldThrow_WhenInputsContainNull()
        {
            TxId txId = new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");

            //Previous
            TransactionInput transactionInput = new TransactionInput(
                new TxId("4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b"),
                1,
                new PreviousOutput(new Satoshi(2_000L), false),
                false,
                4294967293
            );

            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            TransactionOutput transactionOutput1 = new TransactionOutput(
                new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                1,
                new Satoshi(100),
                scriptPubKey
            );

            IEnumerable<TransactionInput> transactionInputs = new[] { transactionInput, null! };
            IEnumerable<TransactionOutput> transactionOutputs = new TransactionOutput[] { transactionOutput1 };


            var ex = Assert.Throws<ArgumentException>(() =>
                new Transaction(txId, wtxId, transactionInputs, transactionOutputs, null, null));

            Assert.Equal("transactionInputs", ex.ParamName);

        }

        [Fact]
        public void Inputs_CannotBeModifiedThroughExposedCollection()
        {
            Transaction tx = CreateValidTransaction(2_000L, 100L);

            var inputs = (IList<TransactionInput>)tx.Inputs;

            TransactionInput transactionInputAdd = new TransactionInput(
                new TxId("4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b"),
                1,
                new PreviousOutput(new Satoshi(2_000L), false),
                false,
                4294967293
            );
            
            Assert.Throws<NotSupportedException>(() => inputs.Add(transactionInputAdd));
            Assert.Throws<NotSupportedException>(() => inputs.RemoveAt(0));
            Assert.Throws<NotSupportedException>(() => inputs.Clear());
            Assert.Throws<NotSupportedException>(() => inputs[0] = transactionInputAdd);

        }

        [Fact]
        public void Outputs_CannotBeModifiedThroughExposedCollection()
        {
            Transaction tx = CreateValidTransaction(2_000L, 100L);

            var outputs = (IList<TransactionOutput>)tx.Outputs;

            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            TransactionOutput transactionOutputAdd = new TransactionOutput(
                new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                1,
                new Satoshi(100),
                scriptPubKey
            );
            
            Assert.Throws<NotSupportedException>(() => outputs.Add(transactionOutputAdd));
            Assert.Throws<NotSupportedException>(() => outputs.RemoveAt(0));
            Assert.Throws<NotSupportedException>(() => outputs.Clear());
            Assert.Throws<NotSupportedException>(() => outputs[0] = transactionOutputAdd);

        }

        [Fact]
        public void Constructor_ShouldThrow_WhenInputsAreEmpty()
        {
            TxId txId = new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");

            //Previous
            IEnumerable<TransactionInput> inputs = [];

            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            TransactionOutput transactionOutput = new TransactionOutput(
                new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                1,
                new Satoshi(100),
                scriptPubKey
            );

            IEnumerable<TransactionOutput> transactionOutputs = new TransactionOutput[] { transactionOutput };

            Assert.Throws<ArgumentException>(() => new Transaction(txId, wtxId, inputs, transactionOutputs, null, null));

        }

        [Fact]
        public void Constructor_ShouldThrow_WhenOutputsAreEmpty()
        {
            TxId txId = new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");

            //Previous
            TransactionInput transactionInput = new TransactionInput(
                new TxId("4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b"),
                1,
                new PreviousOutput(new Satoshi(2_000L), false),
                false,
                4294967293
            );

            IEnumerable<TransactionInput> transactionInputs = new[] { transactionInput };
            IEnumerable<TransactionOutput> outputs = [];

            Assert.Throws<ArgumentException>(() => new Transaction(txId, wtxId, transactionInputs, outputs, null, null));

        }

        [Fact]
        public void Constructor_ShouldThrow_WhenListInputsAreNull()
        {
            TxId txId = new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");

            //Previous
            IEnumerable<TransactionInput> inputs = null!;

            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            TransactionOutput transactionOutput = new TransactionOutput(
                new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                1,
                new Satoshi(100),
                scriptPubKey
            );

            IEnumerable<TransactionOutput> transactionOutputs = new TransactionOutput[] { transactionOutput };

            Assert.Throws<ArgumentNullException>(() => new Transaction(txId, wtxId, inputs, transactionOutputs, null, null));

        }

        [Fact]
        public void Constructor_ShouldThrow_WhenListOutputsAreNull()
        {
            TxId txId = new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");
    
            //Previous
            TransactionInput transactionInput = new TransactionInput(
                new TxId("4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b"),
                1,
                new PreviousOutput(new Satoshi(2_000L), false),
                false,
                4294967293
            );

            IEnumerable<TransactionInput> transactionInputs = new[] { transactionInput };
            IEnumerable<TransactionOutput> outputs = null!;

            Assert.Throws<ArgumentNullException>(() => new Transaction(txId, wtxId, transactionInputs, outputs, null, null));

        }

        [Fact]
        public void Constructor_ShouldCopyInputCollection()
        {
            TxId txId = new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");

            //Previous
            List<TransactionInput> Inputs = [
                new TransactionInput(
                    new TxId("4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b"),
                    1,
                    new PreviousOutput(new Satoshi(2_000L), false),
                    false,
                    4294967293
                )];

            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914AABB", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            TransactionOutput transactionOutput1 = new TransactionOutput(
                new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"),
                1,
                new Satoshi(100),
                scriptPubKey
            );

            IEnumerable<TransactionOutput> transactionOutputs = new[] { transactionOutput1 };

            Transaction transaction = new Transaction(txId, wtxId, Inputs, transactionOutputs, null, null);

            Inputs.Clear();

            Assert.Single(transaction.Inputs);

        }

        [Fact]
        public void Constructor_ShouldCopyOutputCollection()
        {
            TxId txId = new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");
        
            //Previous
            TransactionInput transactionInput = new TransactionInput(
                new TxId("4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b"),
                1,
                new PreviousOutput(new Satoshi(2_000L), false),
                false,
                4294967293
            );

            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            List<TransactionOutput> Outputs = [new TransactionOutput(
                new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"),
                1,
                new Satoshi(100),
                scriptPubKey
            )];

            IEnumerable<TransactionInput> transactionInputs = new[] { transactionInput };

            Transaction transaction = new Transaction(txId, wtxId, transactionInputs, Outputs, null, null);

            Outputs.Clear();

            Assert.Single(transaction.Inputs);
        }

        [Fact]
        public void Constructor_ShouldAllowNullBlockHash()
        {
            TxId txId = new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");
        
            //Previous
            TransactionInput transactionInput = new TransactionInput(
                new TxId("4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b"),
                1,
                new PreviousOutput(new Satoshi(2_000L), false),
                false,
                4294967293
            );

            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            TransactionOutput transactionOutput = new TransactionOutput(
                new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"),
                1,
                new Satoshi(100),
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

            Assert.Null(transaction.BlockHash);
        }

        [Fact]
        public void Constructor_ShouldPreserveBlockHash()
        {
            TxId txId = new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d");
            WtxId wtxId = new WtxId("9b3d5f7a1c2e4068b0d2f4a6c8e0b1d3f5a7c9e1b3d5f7a9c1e3b5d7f9a1c3e5");
        
            //Previous
            TransactionInput transactionInput = new TransactionInput(
                new TxId("2e9faeeb5120d10bd27002c14c13caca1ac9e8aeaeb29aba40f48a701db38153"),
                1,
                new PreviousOutput(new Satoshi(2_000L), false),
                false,
                4294967293
            );

            ScriptPubKey scriptPubKey = new ScriptPubKey("76A914001122", "1BvBMSEYstWetqTFn5Au4m4GFg7xJaNVN2");

            TransactionOutput transactionOutput = new TransactionOutput(
                new TxId("a1075db55d416d3ca199f55b6084e2115b9345e16c5cf302fc80e9d5fbf5d48d"),
                1,
                new Satoshi(100),
                scriptPubKey
            );

            BlockHash blockHash = new BlockHash("00000000000000000000a6fd3716f5b2e6c58feaddcfa3736b7deb016e76cf76");

            IEnumerable<TransactionInput> transactionInputs = new[] { transactionInput };
            IEnumerable<TransactionOutput> transactionOutputs = new[] { transactionOutput };

            Transaction transaction = new Transaction(
                txId,
                wtxId,
                transactionInputs,
                transactionOutputs,
                null,
                blockHash
            );

            Assert.Equal(blockHash, transaction.BlockHash);
        }
    }
}