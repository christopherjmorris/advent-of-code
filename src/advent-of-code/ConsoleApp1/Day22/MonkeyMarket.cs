using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day22;

internal class MonkeyMarket
{
    #region Part One

    public static void PartOne()
    {
        var initialSecrets = File.ReadAllLines(@"Day22\input.txt")
            .Select(input => uint.Parse(input));

        var sum = SumOf2000thSecrets(initialSecrets);

        Console.WriteLine($"Sum of 2000th secrets: {sum}");
    }

    public static ulong SumOf2000thSecrets(IEnumerable<uint> initialSecrets)
    {
        return initialSecrets
            .Select(secret => CalculateNthSecret(secret, 2000))
            .Aggregate(0uL, (running, secret) => running + secret);
    }

    public static uint CalculateNthSecret(uint initialSecret, int numberOfSecrets)
    {
        uint secret = initialSecret;
        for (int n = 0; n < numberOfSecrets; n++)
        {
            secret = NextSecret(secret);
        }

        return secret;
    }

    #endregion

    #region Part Two

    public static IEnumerable<uint> PricesForToday(uint initialSecret)
    {
        uint secret = initialSecret;
        yield return secret % 10;
        for (int i = 0; i < 2000; i++)
        {
            secret = NextSecret(secret);
            yield return secret % 10;
        }
    }

    public static uint GetSellPrice(IEnumerable<uint> prices, int[] priceChangeSequence)
    {
        uint lastPrice = uint.MaxValue;
        bool[] matches = new bool[priceChangeSequence.Length];

        var pricesMatched = 0;
        foreach (var price in prices)
        {
            if (lastPrice != uint.MaxValue)
            {
                var priceChange = (int)price - lastPrice;

                for (int sequencePoint = matches.Length - 1; 0 <= sequencePoint; sequencePoint--)
                {
                    matches[sequencePoint] =
                        (sequencePoint == 0 || matches[sequencePoint - 1])
                        && priceChange == priceChangeSequence[sequencePoint];
                }

                if (matches[^1])
                {
                    return price;
                }
            }

            lastPrice = price;
        }

        return 0;
    }

    public static IEnumerable<int[]> GeneratePossibleSequences(int[] priceChangesSoFar, int position, int currentDrift, int maxPositiveDriftSoFar, int maxNegativeDriftSoFar)
    {
        if (position == priceChangesSoFar.Length)
        {
            yield return priceChangesSoFar;
            yield break;
        }

        for (int nextDrift = maxPositiveDriftSoFar - 9; nextDrift <= maxNegativeDriftSoFar + 9; nextDrift++)
        {
            var nextChange = nextDrift - currentDrift;
            var priceChangesIncludingThisOne = new int[priceChangesSoFar.Length];
            Array.Copy(priceChangesSoFar, priceChangesIncludingThisOne, position);
            priceChangesIncludingThisOne[position] = nextChange;

            var completedSequences = GeneratePossibleSequences(priceChangesIncludingThisOne, position + 1,
                nextDrift, Math.Max(maxPositiveDriftSoFar, nextDrift),
                Math.Min(maxNegativeDriftSoFar, nextDrift));
            foreach (var completedSequence in completedSequences)
            {
                yield return completedSequence;
            }
        }
    }

    public static void PartTwo()
    {
        var initialSecrets = File.ReadAllLines(@"Day22\input.txt")
            .Select(input => uint.Parse(input))
            .ToArray();

        var sequences = GeneratePossibleSequences(new int[4], 0, 0, 0, 0);

        foreach (var priceChangeSequence in sequences.Take(30))
        {
            Console.WriteLine(string.Join('\t', priceChangeSequence));

            var totalBananasForSequence = initialSecrets
                .Select(secret => GetSellPrice(PricesForToday(secret), priceChangeSequence))
                .Sum(price => (long)price);

            Console.WriteLine($"Total price: {totalBananasForSequence}");
        }

    }

    #endregion

    #region Next Secret Calcs

    public static uint NextSecret(uint previousSecret)
    {
        var secret = previousSecret;
        secret = MultStep(secret, 6);
        secret = DivStep(secret, 5);
        secret = MultStep(secret, 11);

        return secret;
    }

    private static uint MultStep(uint previousSecret, int shift)
    {
        ulong previous = previousSecret;
        ulong mult = previousSecret << shift;
        ulong mix = previous ^ mult;
        return (uint)(mix % 16777216);
    }

    private static uint DivStep(uint previousSecret, int shift)
    {
        ulong previous = previousSecret;
        ulong mult = previousSecret >> shift;
        ulong mix = previous ^ mult;
        return (uint)(mix % 16777216);
    }

    #endregion
}