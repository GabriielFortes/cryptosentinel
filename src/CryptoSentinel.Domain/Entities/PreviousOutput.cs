using CryptoSentinel.Domain.ValueObjects;

namespace CryptoSentinel.Domain.Entities
{
    public class PreviousOutput
    {
        public Satoshi Value { get; }
        public bool Generated { get; }

        public PreviousOutput(Satoshi value, bool generated)
        {
            Value = value;
            Generated = generated;
        }
    }
}