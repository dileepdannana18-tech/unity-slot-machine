namespace SlotMachine.Core
{
    /// <summary>
    /// Immutable description of a single reel symbol: how it looks, how often it appears
    /// on a reel strip and what it pays when a full line of three lands.
    /// </summary>
    public sealed class SymbolDefinition
    {
        public SymbolId Id { get; }
        public string DisplayName { get; }

        /// <summary>Path passed to Resources.Load for the symbol sprite (no extension).</summary>
        public string SpriteResourcePath { get; }

        /// <summary>Number of stops this symbol occupies on a reel strip.</summary>
        public int StripCount { get; }

        /// <summary>Payout multiplier applied to the line bet for three of a kind.</summary>
        public int PayoutMultiplier { get; }

        /// <summary>Three sevens is the headline jackpot, used for the celebration popup.</summary>
        public bool IsJackpotSymbol => Id == SymbolId.Seven;

        public SymbolDefinition(SymbolId id, string displayName, string spriteResourcePath,
            int stripCount, int payoutMultiplier)
        {
            Id = id;
            DisplayName = displayName;
            SpriteResourcePath = spriteResourcePath;
            StripCount = stripCount;
            PayoutMultiplier = payoutMultiplier;
        }
    }
}
