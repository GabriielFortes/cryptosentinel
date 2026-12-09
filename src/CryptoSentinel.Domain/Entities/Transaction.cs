using System.Diagnostics;
using CryptoSentinel.Domain.ValueObjects;

namespace CryptoSentinel.Domain.Entities
{
    public class Transaction
    {
        public TxId TxId { get; }  
        public WtxId WtxId { get;}
        private readonly List<TransactionInput> _inputs;
        public IReadOnlyList<TransactionInput> Inputs => _inputs.AsReadOnly();
        private readonly List<TransactionOutput> _outputs;
        public IReadOnlyList<TransactionOutput> Outputs => _outputs.AsReadOnly(); 
        public Satoshi? Fee { get; }
        public BlockHash? BlockHash { get; }

        public Transaction(
            TxId txId,
            WtxId wtxId,
            IEnumerable<TransactionInput> transactionInputs,
            IEnumerable<TransactionOutput> transactionOutputs,
            Satoshi? fee,
            BlockHash? blockHash
        )
        {
            ArgumentNullException.ThrowIfNull(txId);
            ArgumentNullException.ThrowIfNull(wtxId);
            ArgumentNullException.ThrowIfNull(transactionInputs);
            ArgumentNullException.ThrowIfNull(transactionOutputs);

            var inputs = transactionInputs.ToList();
            var outputs = transactionOutputs.ToList();

            if (inputs.Count == 0)
                throw new ArgumentException(
                    "Transaction must contain at least one input.",
                    nameof(transactionInputs));

            if (inputs.Any(x => x is null))
                throw new ArgumentException(
                    "Inputs cannot contain null elements.",
                    nameof(transactionInputs));

            if (outputs.Count == 0)
                throw new ArgumentException(
                    "Transaction must contain at least one output.",
                    nameof(transactionOutputs));

            if (outputs.Any(x => x is null))
                throw new ArgumentException(
                    "Outputs cannot contain null elements.",
                    nameof(transactionOutputs));
            
            foreach (var output in outputs)
            {
                Console.WriteLine($"TXTETEEW2 Transaction TxId: {txId}");
                Console.WriteLine($"Output TxId:      {output.TxId}");
                Console.WriteLine($"São iguais?       {output.TxId == txId}");
            }
            
            if (outputs.Any(x => x.TxId != txId))
            {
                throw new ArgumentException(
                    "All outputs must belong to this transaction.",
                    nameof(transactionOutputs)
                );
            }

            if (outputs.Select(x => x.Index).Distinct().Count() != outputs.Count)
                throw new ArgumentException(
                    "Transaction output indexes must be unique.",
                    nameof(transactionOutputs)
                );
            
            if (outputs.Sum(x => x.Value.Value) > inputs.Sum(x => x.PreviousOutput.Value.Value))
                throw new ArgumentException(
                    "Transaction outputs cannot exceed transaction inputs.",
                    nameof(transactionOutputs)
                );

            _inputs = inputs;
            _outputs = outputs;

            TxId = txId;
            WtxId = wtxId;
            Fee = fee;
            BlockHash = blockHash;
        }
    }
}

