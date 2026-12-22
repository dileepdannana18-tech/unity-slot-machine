namespace SlotMachine.Core
{
    /// <summary>
    /// Every symbol that can appear on a reel. The integer values are stable and are
    /// used as array indices by the paytable and by the reel strip, so do not reorder them.
    /// </summary>
    public enum SymbolId
    {
        Seven = 0,
        Bell = 1,
        Cherry = 2,
        Bar = 3
    }
}
