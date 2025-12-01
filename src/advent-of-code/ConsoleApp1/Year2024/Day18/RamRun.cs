using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day18;

internal class RamRun
{
    public static void PartOne()
    {
        var inputLines = File.ReadAllLines(@"Day18\input.txt");
        var filledGrid = new bool[71][];
        for (int y = 0; y < filledGrid.Length; y++)
        {
            filledGrid[y] = new bool[71];
        }

        foreach (var (x, y) in inputLines.Take(1024).Select(ParseInputLine))
        {
            filledGrid[y][x] = true;
        }

        for (int y = 0; y < filledGrid.Length; y++)
        {
            Console.WriteLine(new string(filledGrid[y].Select(obstructed => obstructed ? '#' : '.').ToArray()));
        }

        if (TryShortestPath(filledGrid, out var shortestPath))
        {
            Console.WriteLine($"Shortest Path: {shortestPath}");
        }
        else
        {
            
        }
        
    }

    public static void PartTwo()
    {
        var inputLines = File.ReadAllLines(@"Day18\input.txt");
        var filledGrid = new bool[71][];
        for (int y = 0; y < filledGrid.Length; y++)
        {
            filledGrid[y] = new bool[71];
        }

        int step;
        for (step = 0; step < 1024; step++)
        {
            var (x, y) = ParseInputLine(inputLines[step]);
            filledGrid[y][x] = true;
        }

        bool continueDropping = true;
        while (continueDropping)
        {
            var (x, y) = ParseInputLine(inputLines[step++]);
            filledGrid[y][x] = true;

            if (!TryShortestPath(filledGrid, out _))
            {
                Console.WriteLine($"First blocking coord: {x},{y}");
                Console.ReadLine();
                continueDropping = false;
            }

        }
    }

    public static (int x, int y) ParseInputLine(string s)
    {
        var split = s.Split(',');
        return (int.Parse(split[0]), int.Parse(split[1]));
    }

    public static bool TryShortestPath(bool[][] filledGrid, out int length)
    {
        int height = filledGrid.Length;
        int width = filledGrid[0].Length;


        var cellCount = width * height;
        var startCell = 0;
        var endCell = cellCount - 1;

        var shortestPathReached = new bool[cellCount];
        var distance = new int[cellCount];

        for (int i = 0; i < cellCount; i++)
        {
            distance[i] = int.MaxValue;
        }
        distance[startCell] = 0;

        while (!shortestPathReached[endCell])
        {
            var next = Enumerable.Range(0, cellCount)
                .Where(c => !shortestPathReached[c] && distance[c] < int.MaxValue)
                .OrderBy(c => distance[c])
                .Take(1);

            int cell;
            try
            {
                cell = next.First();
            }
            catch(Exception)
            {
                length = int.MaxValue;
                return false;
            }

            var x = cell % width;
            var y = cell / width;

            shortestPathReached[y * width + x] = true;
            foreach (var (neighbourX, neighbourY, neighbourCell) in GetNeighbours(x, y, width, height))
            {
                if (shortestPathReached[neighbourCell])
                {
                    continue;
                }
                if (filledGrid[neighbourY][neighbourX])
                {
                    continue;
                }

                distance[neighbourCell] = Math.Min(distance[neighbourCell], distance[cell] + 1);
            }
        }

        length = distance[endCell];
        return true;
    }

    private static IEnumerable<(int x, int y, int cell)> GetNeighbours(int x, int y, int width, int height)
    {
        if (0 < x)
        {
            yield return (x - 1, y, y * width + x - 1);
        }

        if (x + 1 < width)
        {
            yield return (x + 1, y, y * width + x + 1);
        }

        if (0 < y)
        {
            yield return (x, y - 1, (y - 1) * width + x);
        }

        if (y + 1 < height)
        {
            yield return (x, y + 1, (y + 1) * width + x);
        }
    }


}