using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Day22;

internal class MonkeyMarketTests
{
    [Test]
    public void CheckNextTenForExample()
    {
        var initialSecret = 123u;
        uint[] expectedSecrets =
        [
            15887950u,
            16495136u,
            527345u,
            704524u,
            1553684u,
            12683156u,
            11100544u,
            12249484u,
            7753432u,
            5908254u
        ];

        var actualSecrets = new uint[10];
        for (var i = 0; i < actualSecrets.Length; i++)
        {
            actualSecrets[i] = MonkeyMarket.NextSecret(i == 0 ? initialSecret : actualSecrets[i - 1]);
        }

        Assert.That(actualSecrets, Is.EqualTo(expectedSecrets));
    }

    [Test]
    public void TestSumExample()
    {
        var initialSecrets = new uint[] { 1u, 10u, 100u, 2024u };
        var sum = MonkeyMarket.SumOf2000thSecrets(initialSecrets);

        Assert.That(sum, Is.EqualTo(37327623));
    }
}