using System;

namespace SlotMachine.Core
{
    /// <summary>
    /// A reel strip: the fixed circular list of symbols a single reel shows as it
    /// rotates. Symbols are laid out in the order given by the paytable weights and
    /// then shuffled once per session so the same neighbouring pairs do not appear
    /// on every spin, while keeping the exact symbol counts (and therefore the
    /// documented probabilities) intact.
    /// </summary>
    public sealed class ReelStrip
    {
        private readonly SymbolId[] _stops;

        public int Length => _stops.Length;

        public ReelStrip(IRandomSource random)
        {
            _stops = BuildShuffledStops(random);
        }

        private static SymbolId[] BuildShuffledStops(IRandomSource random)
        {
            var stops = new SymbolId[Paytable.StripLength];
            int index = 0;
            foreach (var symbol in Paytable.All)
            {
                for (int i = 0; i < symbol.StripCount; i++)
                {
                    stops[index++] = symbol.Id;
                }
            }

            // Fisher-Yates shuffle.
            for (int i = stops.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (stops[i], stops[j]) = (stops[j], stops[i]);
            }

            BreakLongRuns(stops, random);
            return stops;
        }

        /// <summary>
        /// Three identical symbols in a row would show up as a full line of one symbol
        /// simply by stopping there, which makes the strip look mechanical. Swapping a
        /// neighbour out keeps the counts and probabilities untouched.
        /// </summary>
        private static void BreakLongRuns(SymbolId[] stops, IRandomSource random)
        {
            for (int i = 0; i < stops.Length; i++)
            {
                int a = i % stops.Length;
                int b = (i + 1) % stops.Length;
                int c = (i + 2) % stops.Length;
                if (stops[a] != stops[b] || stops[b] != stops[c]) continue;

                int swapWith = random.Next(stops.Length);
                (stops[c], stops[swapWith]) = (stops[swapWith], stops[c]);
            }
        }

        /// <summary>Symbol at a stop, wrapping around the circle.</summary>
        public SymbolId SymbolAt(int stopIndex)
        {
            int wrapped = ((stopIndex % Length) + Length) % Length;
            return _stops[wrapped];
        }

        /// <summary>
        /// The three symbols visible in a window when the strip is stopped at
        /// <paramref name="topStop"/>: top, centre and bottom row.
        /// </summary>
        public SymbolId[] VisibleSymbols(int topStop)
        {
            return new[]
            {
                SymbolAt(topStop),
                SymbolAt(topStop + 1),
                SymbolAt(topStop + 2)
            };
        }
    }
}
