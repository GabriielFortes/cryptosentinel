using System.Text.RegularExpressions;

namespace CryptoSentinel.Domain.ValueObjects
{
    public sealed class ScriptPubKey
    {
        public string Hex { get; }
        public string? Address { get; }
        public string Type { get; }

        public ScriptPubKey(string hex, string? address = null, string type = "unknown")
        {
            ArgumentNullException.ThrowIfNull(hex, nameof(hex));
            ArgumentNullException.ThrowIfNull(type, nameof(type));

            if (string.IsNullOrWhiteSpace(hex))
                throw new ArgumentException(
                    "ScriptPubKey cannot be empty.", 
                    nameof(hex));

            if (!Regex.IsMatch(hex, "^(?:[0-9a-fA-F]{2})+$"))
                throw new ArgumentException(
                    "ScriptPubKey must contain valid hexadecimal bytes.", 
                    nameof(hex));

            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException(
                    "ScriptPubKey type cannot be empty.", 
                    nameof(type));

            Hex = hex.ToLowerInvariant();
            Address = address;
            Type = type.ToLowerInvariant();
        }
    }
}

