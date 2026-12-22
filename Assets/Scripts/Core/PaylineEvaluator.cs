namespace SlotMachine.Core
{
    /// <summary>
    /// Checks the centre payline. The brief's rule is simple: the player wins when all
    /// three reels land on the same symbol, so that is the only paying condition here.
    /// </summary>
    public static class PaylineEvaluator
    {
        public static WinEvaluation Evaluate(SymbolId[] paylineSymbols, int bet)
        {
            if (paylineSymbols == null || paylineSymbols.Length < GameSettings.MatchingSymbolsToWin)
            {
                return WinEvaluation.Lose();
            }

            SymbolId first = paylineSymbols[0];
            for (int i = 1; i < GameSettings.MatchingSymbolsToWin; i++)
            {
                if (paylineSymbols[i] != first)
                {
                    return WinEvaluation.Lose();
                }
            }

            return WinEvaluation.Win(Paytable.Get(first), bet);
        }
    }
}
