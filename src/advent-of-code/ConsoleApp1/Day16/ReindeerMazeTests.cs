using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Structures;
using NUnit.Framework;

namespace ConsoleApp1.Day16;

internal class ReindeerMazeTests
{
    private static string[] ExampleOne = new[]
    {
        "###############",
        "#.......#....E#",
        "#.#.###.#.###.#",
        "#.....#.#...#.#",
        "#.###.#####.#.#",
        "#.#.#.......#.#",
        "#.#.#####.###.#",
        "#...........#.#",
        "###.#.#####.#.#",
        "#...#.....#.#.#",
        "#.#.#.###.#.#.#",
        "#.....#...#.#.#",
        "#.###.#.#.#.#.#",
        "#S..#.....#...#",
        "###############",
        ""
    };

    [Test]
    public void ExampleOneGivesExpectedAnswer()
    {
        var maze = Grid.ParseFromStringArray(ExampleOne);

        var minimumCost = ReindeerMaze.MinimumCost(maze, 1, 13, 13, 1);

        Assert.That(minimumCost, Is.EqualTo(7036));
    }
}