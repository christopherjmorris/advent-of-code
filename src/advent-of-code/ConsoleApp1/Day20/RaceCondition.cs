using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Structures;

namespace ConsoleApp1.Day20;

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

        var totalSavingsAtLeast100 = CalculatePartOne(map);

        Console.WriteLine($"Part One: {totalSavingsAtLeast100}");
    }

    public static int CalculatePartOne(Grid<char> map)
    {
        var distances = FindRoute(map);

        var totalSavingsAtLeast100 = GetAllCheatsImpacts(distances)
            .Count(saving => 100 <= saving);

        return totalSavingsAtLeast100;
    }

    public static IEnumerable<int> GetAllCheatsImpacts(Grid<int> distances)
    {
        return distances.EnumerateCells()
            .Where(cell => distances[cell] < int.MaxValue)
            .SelectMany(cell => GetSavingsOfCheatsFrom(cell, distances));
    }

    public static IEnumerable<int> GetSavingsOfCheatsFrom((int x, int y) cheatStartCell, Grid<int> distances)
    {
        return distances.GetCellsAtManhattanDistance2From(cheatStartCell)
            .SelectMany(cheatEndCell => GetSavingBetween(cheatStartCell, cheatEndCell, distances));
    }

    public static IEnumerable<int> GetSavingBetween((int x, int y) cheatStartCell, (int x, int y) cheatEndCell, Grid<int> distances)
    {
        if (distances[cheatEndCell] < int.MaxValue)
        {
            var cheatSaving = distances[cheatEndCell] - distances[cheatStartCell] - 2;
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