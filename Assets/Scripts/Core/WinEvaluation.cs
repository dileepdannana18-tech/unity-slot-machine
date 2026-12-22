namespace SlotMachine.Core
{
    /// <summary>Outcome of checking the payline for a single spin.</summary>
    public readonly struct WinEvaluation
    {
        public readonly bool IsWin;
        public readonly bool IsJackpot;
        public readonly SymbolId Symbol;
        public readonly int Multiplier;
        public readonly int Payout;

        private WinEvaluation(bool isWin, bool isJackpot, SymbolId symbol, int multiplier, int payout)
        {
            IsWin = isWin;
            IsJackpot = isJackpot;
            Symbol = symbol;
            Multiplier = multiplier;
            Payout = payout;
        }

        public static WinEvaluation Lose() => new WinEvaluation(false, false, default, 0, 0);

        public static WinEvaluation Win(SymbolDefinition symbol, int bet)
        {
            int payout = symbol.PayoutMultiplier * bet;
            return new WinEvaluation(true, symbol.IsJackpotSymbol, symbol.Id,
                symbol.PayoutMultiplier, payout);
        }
    }
}
