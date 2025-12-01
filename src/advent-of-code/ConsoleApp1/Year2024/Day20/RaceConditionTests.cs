using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Structures;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day20;

internal class RaceConditionTests
{
    public static string[] ExampleMap = new[]
    {
        "###############",
        "#...#...#.....#",
        "#.#.#.#.#.###.#",
        "#S#...#.#.#...#",
        "#######.#.#.###",
        "#######.#.#...#",
        "#######.#.###.#",
        "###..E#...#...#",
        "###.#######.###",
        "#...###...#...#",
        "#.#####.#.###.#",
        "#.#...#.#.#...#",
        "#.#.#.#.#.#.###",
        "#...#...#...###",
        "###############"
    };

    private static Grid<char> GetExampleMap()
    {
        var map = new Grid<char>(ExampleMap[0].Length, ExampleMap.Length);
        for (int y = 0; y < ExampleMap.Length; y++)
        {
            map.SetRow(y, ExampleMap[y].ToCharArray());
        }

        return map;
    }

    [TestCase(7, 1, 9, 1, 12)]
    [TestCase(9, 7, 11, 7, 20)]
    public void CheckCheatSaving(int startX, int startY, int endX, int endY, int expectedSaving)
    {
        var map = GetExampleMap();
        var distances = RaceCondition.FindRoute(map);

        Assert.That(RaceCondition.GetSavingBetween((startX, startY), (endX, endY), distances, 2).First(), Is.EqualTo(expectedSaving));
    }

    [Test]
    public void CheckTotalSaving()
    {
        var map = GetExampleMap();
        var distances = RaceCondition.FindRoute(map);

        var expectedSavingValues = Enumerable.Repeat(2, 14)
            .Concat(Enumerable.Repeat(4, 14))
            .Concat(Enumerable.Repeat(6, 2))
            .Concat(Enumerable.Repeat(8, 4))
            .Concat(Enumerable.Repeat(10, 2))
            .Concat(Enumerable.Repeat(12, 3))
            .Concat(Enumerable.Repeat(20, 1))
            .Concat(Enumerable.Repeat(36, 1))
            .Concat(Enumerable.Repeat(38, 1))
            .Concat(Enumerable.Repeat(40, 1))
            .Concat(Enumerable.Repeat(64, 1));

        var allSavings = RaceCondition.GetAllCheatsImpacts(distances, 2)
            .Where(saving => saving > 0);
        Assert.That(allSavings, Is.EquivalentTo(expectedSavingValues));
    }

    [Test]
    public void CheckTotalSavingsCheatUpTo20()
    {
        var map = GetExampleMap();
        var distances = RaceCondition.FindRoute(map);

        var expectedSavingValues = Enumerable.Repeat(50, 32)
            .Concat(Enumerable.Repeat(52, 31))
            .Concat(Enumerable.Repeat(54, 29))
            .Concat(Enumerable.Repeat(56, 39))
            .Concat(Enumerable.Repeat(58, 25))
            .Concat(Enumerable.Repeat(60, 23))
            .Concat(Enumerable.Repeat(62, 20))
            .Concat(Enumerable.Repeat(64, 19))
            .Concat(Enumerable.Repeat(66, 12))
            .Concat(Enumerable.Repeat(68, 14))
            .Concat(Enumerable.Repeat(70, 12))
            .Concat(Enumerable.Repeat(72, 22))
            .Concat(Enumerable.Repeat(74, 4))
            .Concat(Enumerable.Repeat(76, 3));

        var allSavings = RaceCondition.GetAllCheatsImpacts(distances, 20)
            .Where(saving => saving >= 50);
        Assert.That(allSavings, Is.EquivalentTo(expectedSavingValues));
    }
}