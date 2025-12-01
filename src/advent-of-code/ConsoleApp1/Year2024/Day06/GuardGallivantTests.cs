using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day06;

internal class GuardGallivantTests
{
    public static readonly string[] example = new[]
    {
        "....#.....",
        ".........#",
        "..........",
        "..#.......",
        ".......#..",
        "..........",
        ".#..^.....",
        "........#.",
        "#.........",
        "......#...",
    };

    [Test]
    public void ParseAndPredict()
    {
        var (map, startX, startY) = GuardGallivant.ParseInput(example);
        GuardGallivant.PredictGuardMovement(map, startX, startY, Direction.North);
        Assert.That(map.VisitedSpacesCount, Is.EqualTo(41));
    }

    [Test]
    public void CountLoops()
    {
        var (map, startX, startY) = GuardGallivant.ParseInput(example);
        Assert.That(GuardGallivant.LoopCount(map, startX, startY, Direction.North), Is.EqualTo(6));
    }
}