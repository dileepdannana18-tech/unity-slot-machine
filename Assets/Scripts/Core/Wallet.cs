using System;

namespace SlotMachine.Core
{
    /// <summary>
    /// Holds the player's credits and the current bet. Every change goes through this
    /// class so the HUD never has to guess what the balance is and a bet can never be
    /// placed with money the player does not have.
    /// </summary>
    public sealed class Wallet
    {
        private int _betLevelIndex;

        public int Credits { get; private set; }
        public int CurrentBet => GameSettings.BetLevels[_betLevelIndex];

        /// <summary>Raised whenever credits or the bet change.</summary>
        public event Action Changed;

        public Wallet(int startingCredits)
        {
            Credits = startingCredits;
        }

        public bool CanAfford(int amount) => Credits >= amount;

        /// <summary>Deducts the current bet. Returns false when the player cannot cover it.</summary>
        public bool TryPlaceBet()
        {
            return TryPlaceBet(CurrentBet);
        }

        public bool TryPlaceBet(int amount)
        {
            if (amount <= 0 || Credits < amount) return false;
            Credits -= amount;
            Changed?.Invoke();
            return true;
        }

        public void AddWinnings(int amount)
        {
            if (amount <= 0) return;
            Credits += amount;
            Changed?.Invoke();
        }

        /// <summary>Cycles the bet up or down through the configured levels.</summary>
        public void AdjustBet(int direction)
        {
            int levels = GameSettings.BetLevels.Length;
            _betLevelIndex = ((_betLevelIndex + direction) % levels + levels) % levels;
            Changed?.Invoke();
        }
    }
}
