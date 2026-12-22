using System;
using System.Security.Cryptography;

namespace SlotMachine.Core
{
    /// <summary>
    /// Abstraction over the source of randomness so the game can run on a
    /// cryptographically seeded generator in play and on a fixed seed in tests
    /// and simulations.
    /// </summary>
    public interface IRandomSource
    {
        /// <summary>Uniform integer in [0, exclusiveMax).</summary>
        int Next(int exclusiveMax);

        /// <summary>Uniform double in [0,1).</summary>
        double NextDouble();
    }

    /// <summary>
    /// Default generator. The seed is drawn from the OS cryptographic random
    /// generator, so two sessions never share a sequence and the reel outcome
    /// cannot be predicted from the time or from earlier spins.
    /// </summary>
    public sealed class CryptoRandomSource : IRandomSource
    {
        private readonly Random _random;
        public int Seed { get; }

        public CryptoRandomSource()
        {
            var bytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            Seed = BitConverter.ToInt32(bytes, 0);
            _random = new Random(Seed);
        }

        public int Next(int exclusiveMax) => _random.Next(exclusiveMax);
        public double NextDouble() => _random.NextDouble();
    }

    /// <summary>Deterministic generator for the Monte Carlo RTP report and unit checks.</summary>
    public sealed class SeededRandomSource : IRandomSource
    {
        private readonly Random _random;
        public int Seed { get; }

        public SeededRandomSource(int seed)
        {
            Seed = seed;
            _random = new Random(seed);
        }

        public int Next(int exclusiveMax) => _random.Next(exclusiveMax);
        public double NextDouble() => _random.NextDouble();
    }
}
