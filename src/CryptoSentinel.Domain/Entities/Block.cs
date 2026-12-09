using CryptoSentinel.Domain.ValueObjects;

namespace CryptoSentinel.Domain.Entities
{
    public class Block
    {
        public BlockHash Hash { get; }
        public BlockHash? PreviousBlockHash { get; }
        public int Height { get; }
        public DateTimeOffset Timestamp { get; }
        public IReadOnlyList<Transaction> Transactions { get; }

        public Block(
            BlockHash blockHash,
            BlockHash? previousBlockHash,
            int height,
            DateTimeOffset timestamp,
            IEnumerable<Transaction> transactions
        )
        {
            ArgumentNullException.ThrowIfNull(blockHash);
            ArgumentNullException.ThrowIfNull(transactions);            

            if (height < 0) 
                throw new ArgumentOutOfRangeException(nameof(height));

            if (height == 0 && previousBlockHash != null)
                throw new ArgumentException(
                    "Genesis block cannot have a previous block hash.", 
                    nameof(previousBlockHash));

            if (height > 0 && previousBlockHash is null)
                throw new ArgumentException(
                    "Non-Genesis blocks must have a previous block hash.", 
                    nameof(previousBlockHash));

            if (timestamp == default)
                throw new ArgumentException(
                    "Timestamp must be provided.",
                    nameof(timestamp));
            
            var transactionsList = transactions.ToList();

            if (transactionsList.Count < 1)
                throw new ArgumentException(
                    "Block must contain at least one transaction.",
                    nameof(transactions));
            
            if (transactionsList.Any(x => x is null))
                throw new ArgumentException(
                    "Block cannot contain null transactions.",
                    nameof(transactions));

            Hash = blockHash;
            PreviousBlockHash = previousBlockHash; 
            Height = height;
            Timestamp = timestamp;
            Transactions = transactionsList.AsReadOnly();
        }
    }
}