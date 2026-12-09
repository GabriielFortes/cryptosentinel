using CryptoSentinel.Domain.ValueObjects;

namespace CryptoSentinel.Domain.Entities
{
    public class TransactionOutput
    {
        public TxId TxId { get; }
        public int Index { get; }
        public Satoshi Value { get; }
        public ScriptPubKey ScriptPubKey { get; }

        public TransactionOutput(
            TxId txId,
            int index,
            Satoshi value,
            ScriptPubKey scriptPubKey)
        {
            if (txId is null)
                throw new ArgumentNullException(nameof(txId));

            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            TxId = txId;
            Index = index;
            Value = value;
            ScriptPubKey = scriptPubKey;
        }
    }
}

