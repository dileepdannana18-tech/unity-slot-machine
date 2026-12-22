namespace SlotMachine.Core
{
    /// <summary>
    /// Everything one spin produced: where every reel stopped, what is visible in
    /// each window, which symbols landed on the payline and what it paid.
    /// The view reads this object to animate the reels, it never re-rolls anything.
    /// </summary>
    public sealed class SpinResult
    {
        /// <summary>Stop index per reel (index of the top visible symbol).</summary>
        public int[] TopStops { get; }

        /// <summary>Visible symbols per reel, rows ordered top to bottom.</summary>
        public SymbolId[][] VisibleSymbols { get; }

        /// <summary>The three symbols on the centre payline.</summary>
        public SymbolId[] PaylineSymbols { get; }

        public WinEvaluation Win { get; }

        /// <summary>True when the spin was granted by the free spin bonus.</summary>
        public bool IsFreeSpin { get; }

        /// <summary>Free spins this spin awarded (three bells).</summary>
        public int FreeSpinsAwarded { get; }

        /// <summary>Bet that was at risk on this spin; free spins risk nothing.</summary>
        public int Bet { get; }

        public SpinResult(int[] topStops, SymbolId[][] visibleSymbols, WinEvaluation win,
            bool isFreeSpin, int freeSpinsAwarded, int bet)
        {
            TopStops = topStops;
            VisibleSymbols = visibleSymbols;
            PaylineSymbols = new SymbolId[visibleSymbols.Length];
            for (int reel = 0; reel < visibleSymbols.Length; reel++)
            {
                PaylineSymbols[reel] = visibleSymbols[reel][GameSettings.PaylineRow];
            }
            Win = win;
            IsFreeSpin = isFreeSpin;
            FreeSpinsAwarded = freeSpinsAwarded;
            Bet = bet;
        }
    }
}
