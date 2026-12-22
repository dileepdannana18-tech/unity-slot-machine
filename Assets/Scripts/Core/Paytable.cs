using System;
using System.Collections.Generic;
using System.Text;

namespace SlotMachine.Core
{
    /// <summary>
    /// The paytable is the single source of truth for symbol weights and payouts.
    /// Strip counts double as probabilities: a symbol with 6 of the 60 stops on a reel
    /// shows up in that column 10% of the time, which is exactly how a physical
    /// machine's reel strip behaves. Payouts are multipliers of the line bet.
    /// </summary>
    public static class Paytable
    {
        public const int StripLength = 60;

        private static readonly SymbolDefinition[] Symbols =
        {
            new SymbolDefinition(SymbolId.Seven,  "Seven",  "Art/symbol_seven",  8, 60),
            new SymbolDefinition(SymbolId.Bell,   "Bell",   "Art/symbol_bell",  10, 25),
            new SymbolDefinition(SymbolId.Cherry, "Cherry", "Art/symbol_cherry", 18, 10),
            new SymbolDefinition(SymbolId.Bar,    "Bar",    "Art/symbol_bar",   24,  6)
        };

        public static IReadOnlyList<SymbolDefinition> All => Symbols;

        public static SymbolDefinition Get(SymbolId id) => Symbols[(int)id];

        /// <summary>Probability that one reel stops on the given symbol.</summary>
        public static double ProbabilityOf(SymbolId id) => (double)Get(id).StripCount / StripLength;

        /// <summary>
        /// Theoretical return to player for the single centre payline, assuming
        /// independent reels and a uniform stop index. Three of a kind pays the
        /// symbol multiplier, everything else pays nothing.
        /// </summary>
        public static double CentreLineRtp()
        {
            double rtp = 0.0;
            foreach (var symbol in Symbols)
            {
                double p = ProbabilityOf(symbol.Id);
                rtp += p * p * p * symbol.PayoutMultiplier;
            }
            return rtp;
        }

        /// <summary>Human readable breakdown, used by the editor tools and the README.</summary>
        public static string DescribeRtp()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Symbol   Stops  Chance   Payout  Contribution");
            foreach (var symbol in Symbols)
            {
                double p = ProbabilityOf(symbol.Id);
                double contribution = p * p * p * symbol.PayoutMultiplier;
                sb.AppendLine(string.Format("{0,-8} {1,5}  {2,6:P2}   {3,5}x  {4,11:P3}",
                    symbol.DisplayName, symbol.StripCount, p, symbol.PayoutMultiplier, contribution));
            }
            sb.AppendLine(string.Format("Centre line RTP: {0:P2}", CentreLineRtp()));
            return sb.ToString();
        }
    }
}
