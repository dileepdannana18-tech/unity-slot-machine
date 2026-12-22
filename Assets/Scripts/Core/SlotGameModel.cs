using System;

namespace SlotMachine.Core
{
    /// <summary>
    /// The rules engine. It owns the reel strips, the random source and the wallet, and
    /// resolves a spin into a <see cref="SpinResult"/>. It knows nothing about Unity, so
    /// the same code drives the game, the automated RTP simulation and any future tests.
    /// </summary>
    public sealed class SlotGameModel
    {
        private readonly ReelStrip[] _strips;
        private readonly IRandomSource _random;

        public Wallet Wallet { get; }

        /// <summary>Free spins left to play; they cost nothing and pay the current bet.</summary>
        public int FreeSpinsRemaining { get; private set; }

        public int TotalSpins { get; private set; }
        public int TotalWagered { get; private set; }
        public int TotalWon { get; private set; }

        public SlotGameModel(IRandomSource random, int startingCredits)
        {
            _random = random ?? throw new ArgumentNullException(nameof(random));
            Wallet = new Wallet(startingCredits);

            _strips = new ReelStrip[GameSettings.ReelCount];
            for (int reel = 0; reel < _strips.Length; reel++)
            {
                _strips[reel] = new ReelStrip(random);
            }
        }

        public ReelStrip StripFor(int reelIndex) => _strips[reelIndex];

        /// <summary>A spin is possible while free spins remain or the player can cover the bet.</summary>
        public bool CanSpin => FreeSpinsRemaining > 0 || Wallet.CanAfford(Wallet.CurrentBet);

        /// <summary>
        /// Plays one spin. Returns null when the player cannot afford it, so callers
        /// must check <see cref="CanSpin"/> or handle the null.
        /// </summary>
        public SpinResult Spin()
        {
            bool isFreeSpin = FreeSpinsRemaining > 0;
            int bet = Wallet.CurrentBet;

            if (isFreeSpin)
            {
                FreeSpinsRemaining--;
            }
            else if (!Wallet.TryPlaceBet(bet))
            {
                return null;
            }

            var stops = new int[GameSettings.ReelCount];
            var visible = new SymbolId[GameSettings.ReelCount][];

            for (int reel = 0; reel < GameSettings.ReelCount; reel++)
            {
                // A uniform stop index across the whole strip is what makes the
                // documented symbol probabilities exact: the strip *is* the distribution.
                int stop = _random.Next(_strips[reel].Length);
                stops[reel] = stop;
                visible[reel] = _strips[reel].VisibleSymbols(stop);
            }

            var payline = new SymbolId[GameSettings.ReelCount];
            for (int reel = 0; reel < GameSettings.ReelCount; reel++)
            {
                payline[reel] = visible[reel][GameSettings.PaylineRow];
            }

            var win = PaylineEvaluator.Evaluate(payline, bet);
            int freeSpinsAwarded = 0;

            if (win.IsWin)
            {
                Wallet.AddWinnings(win.Payout);
                TotalWon += win.Payout;

                if (win.Symbol == SymbolId.Bell)
                {
                    freeSpinsAwarded = GameSettings.FreeSpinsAwarded;
                    FreeSpinsRemaining += freeSpinsAwarded;
                }
            }

            if (!isFreeSpin)
            {
                TotalWagered += bet;
            }
            TotalSpins++;

            return new SpinResult(stops, visible, win, isFreeSpin, freeSpinsAwarded, bet);
        }

        /// <summary>
        /// Runs many spins on a private copy of the model and reports the measured
        /// return to player. Used by the editor tool and to sanity check the paytable.
        /// </summary>
        public static SimulationReport Simulate(int spins, int seed)
        {
            var model = new SlotGameModel(new SeededRandomSource(seed), int.MaxValue / 4);
            for (int i = 0; i < spins; i++)
            {
                model.Spin();
            }
            return new SimulationReport(spins, model.TotalWagered, model.TotalWon);
        }
    }

    /// <summary>Result of a Monte Carlo run over the paytable.</summary>
    public readonly struct SimulationReport
    {
        public readonly int Spins;
        public readonly long Wagered;
        public readonly long Won;

        public SimulationReport(int spins, long wagered, long won)
        {
            Spins = spins;
            Wagered = wagered;
            Won = won;
        }

        public double Rtp => Wagered == 0 ? 0 : (double)Won / Wagered;
    }
}
