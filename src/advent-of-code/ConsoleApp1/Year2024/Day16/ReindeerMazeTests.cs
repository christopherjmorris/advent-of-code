using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Structures;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day16;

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

        var minimumCostToHorizontal = ReindeerMaze.MinimumCost(maze, out var distances1, maze.IndexFromCoord(1, 13), maze.IndexFromCoord(13, 1));
        var minimumCostToVertical = ReindeerMaze.MinimumCost(maze, out var distances2, maze.IndexFromCoord(1, 13), maze.IndexFromCoord(13, 1) + maze.CellCount);

        Assert.That(Math.Min(minimumCostToHorizontal, minimumCostToVertical), Is.EqualTo(7036));
    }
}