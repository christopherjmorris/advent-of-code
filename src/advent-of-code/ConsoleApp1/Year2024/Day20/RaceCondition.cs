using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Structures;

namespace ConsoleApp1.Year2024.Day20;

internal class RaceCondition
{
    public static void PartOne()
    {
        // Note: need to have no empty line at end of input
        var input = File.ReadAllLines(@"Day20\input.txt");
        var map = new Grid<char>(input[0].Length, input.Length);
        for (int y = 0; y < input.Length; y++)
        {
            map.SetRow(y, input[y].ToCharArray());
        }

        var countSavingsAtLeast100 = CountCheatsSavingAtLeast100OfLengthUpTo(2, map);

        Console.WriteLine($"Part One: {countSavingsAtLeast100}");
    }

    public static void PartTwo()
    {
        // Note: need to have no empty line at end of input
        var input = File.ReadAllLines(@"Day20\input.txt");
        var map = new Grid<char>(input[0].Length, input.Length);
        for (int y = 0; y < input.Length; y++)
        {
            map.SetRow(y, input[y].ToCharArray());
        }

        var countSavingsAtLeast100 = CountCheatsSavingAtLeast100OfLengthUpTo(20, map);

        Console.WriteLine($"Part Two: {countSavingsAtLeast100}");
    }

    public static int CountCheatsSavingAtLeast100OfLengthUpTo(int maxCheatLength, Grid<char> map)
    {
        var distances = FindRoute(map);

        var totalSavingsAtLeast100 = GetAllCheatsImpacts(distances, maxCheatLength)
            .Count(saving => 100 <= saving);

        return totalSavingsAtLeast100;
    }


    public static IEnumerable<int> GetAllCheatsImpacts(Grid<int> distances, int maxCheatLength)
    {
        return distances.EnumerateCells()
            .Where(cell => distances[cell] < int.MaxValue)
            .SelectMany(cell => Enumerable.Range(2, maxCheatLength - 1).Select(cheatDistance => (cell, cheatDistance)))
            .SelectMany(cellAndDistance => GetSavingsOfCheatsFrom(cellAndDistance.cell, distances, cellAndDistance.cheatDistance));
    }

    public static IEnumerable<int> GetSavingsOfCheatsFrom((int x, int y) cheatStartCell, Grid<int> distances, int cheatDistance)
    {
        return distances.GetCellsAtManhattanDistanceFrom(cheatStartCell, cheatDistance)
            .SelectMany(cheatEndCell => GetSavingBetween(cheatStartCell, cheatEndCell, distances, cheatDistance));
    }

    public static IEnumerable<int> GetSavingBetween((int x, int y) cheatStartCell, (int x, int y) cheatEndCell,
        Grid<int> distances, int cheatDistance)
    {
        if (distances[cheatEndCell] < int.MaxValue)
        {
            var cheatSaving = distances[cheatEndCell] - distances[cheatStartCell] - cheatDistance;
            yield return cheatSaving;
        }
    }


    public static Grid<int> FindRoute(Grid<char> map)
    {
        var distances = Grid<int>.From(map);
        distances.Initialize(int.MaxValue);

        var cell = map.FindFirst(c => c == 'S');
        var currentDistance = 0;
        distances[cell] = currentDistance++;

        while (map[cell] != 'E')
        {
            // Find the next cell in the path
           cell = map
                .GetAdjacents(cell)
                .First(neighbour => map[neighbour] != '#' && distances[neighbour] == int.MaxValue);

            distances[cell] = currentDistance++;
        }

        return distances;
    }


}