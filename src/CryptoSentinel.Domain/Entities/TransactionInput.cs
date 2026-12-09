using CryptoSentinel.Domain.ValueObjects;

namespace CryptoSentinel.Domain.Entities
{
    public class TransactionInput
    {
        public TxId? PreviousTxId { get; }
        public int? PreviousOutputIndex { get; }
        public PreviousOutput? PreviousOutput { get; }
        public bool IsCoinbase { get; }
        public uint Sequence { get; }

        public TransactionInput(
                TxId? previousTxId, 
                int? previousOutputIndex,
                PreviousOutput? previousOutput,
                bool isCoinbase,
                uint sequence
                )
        {
            if (!isCoinbase)
            {
                ArgumentNullException.ThrowIfNull(previousTxId);

                if (previousOutputIndex is null)
                    throw new ArgumentNullException(nameof(previousOutputIndex));

                ArgumentNullException.ThrowIfNull(previousOutput);
            }
            else
            {
                if (previousTxId is not null ||
                    previousOutputIndex is not null ||
                    PreviousOutput is not null)
                {
                    throw new ArgumentException(
                        "Coinbase inputs cannot reference a previous output."
                    );
                }
            }

            if (previousOutputIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(previousOutputIndex));

            PreviousTxId = previousTxId;
            PreviousOutputIndex = previousOutputIndex;
            PreviousOutput = previousOutput;
            IsCoinbase = isCoinbase;
            Sequence = sequence;
        }
    }
}