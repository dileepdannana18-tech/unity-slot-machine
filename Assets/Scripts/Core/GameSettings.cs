namespace SlotMachine.Core
{
    /// <summary>
    /// Tunable rules of the game in one place so the values are easy to review
    /// without digging through the presentation code.
    /// </summary>
    public static class GameSettings
    {
        /// <summary>Number of reels (three windows, as in the supplied cabinet art).</summary>
        public const int ReelCount = 3;

        /// <summary>Symbols visible per reel window: top, centre and bottom row.</summary>
        public const int VisibleRows = 3;

        /// <summary>The payline is the centre row; three matching symbols there win.</summary>
        public const int PaylineRow = 1;

        /// <summary>Bet options offered by the bet buttons, in credits.</summary>
        public static readonly int[] BetLevels = { 10, 50, 100 };

        /// <summary>Credits the player starts a fresh session with.</summary>
        public const int StartingCredits = 1000;

        /// <summary>Free spins awarded for three bells on the payline.</summary>
        public const int FreeSpinsAwarded = 3;

        /// <summary>How many of the three reels must match for a win.</summary>
        public const int MatchingSymbolsToWin = 3;
    }
}
