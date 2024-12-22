using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day22;

internal class MonkeyMarket
{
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
}