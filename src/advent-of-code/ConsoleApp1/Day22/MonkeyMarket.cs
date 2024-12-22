using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day22;

internal class MonkeyMarket
{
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