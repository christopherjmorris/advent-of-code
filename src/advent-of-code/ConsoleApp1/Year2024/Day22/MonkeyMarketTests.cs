using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

namespace ConsoleApp1.Year2024.Day22;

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

    [Test]
    public void Example_Prices()
    {
        var initialSecret = 123u;

        var expectedPrices = new uint[] { 3u, 0u, 6u, 5u, 4u, 4u, 6u, 4u, 4u, 2u };
        var actual = MonkeyMarket.PricesForToday(initialSecret).Take(10);
        
        Assert.That(actual, Is.EqualTo(expectedPrices));
    }

    [Test]
    public void Example_SellSequence()
    {
        var initialSecret = 123u;

        var sellPrice = MonkeyMarket.GetSellPrice(MonkeyMarket.PricesForToday(initialSecret), [-1, -1, 0, 2]);

        Assert.That(sellPrice, Is.EqualTo(6));

    }

    [Test]
    public void SellSequence_WithOverlappingPriceSequence_FindsTheFullSequence()
    {
        // make sure that a full sequence that starts inside another partial sequence is still found
        var initialSecret = 123u;

        uint[] sellPrices = [1u, 2u, 1u, 2u, 1u, 2u, 3u];
        // price changes: +1, -1, +1, -1, +1, +1

        var sellPrice = MonkeyMarket.GetSellPrice(sellPrices, [1, -1, 1, 1]);

        Assert.That(sellPrice, Is.EqualTo(3));
    }
}