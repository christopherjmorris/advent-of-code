using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic.CompilerServices;

namespace ConsoleApp1.Year2024.Day08;

internal class Location
{
    public Location(int x, int y)
    {
        _x = x;
        _y = y;
    }

    public bool WithinArea(int width, int height)
    {
        return 0 <= _x && _x < width
            && 0 <= _y && _y < height;
    }

    public int GetIndexWithinArea(int width, int height)
    {
        return _y * width + _x;
    }

    public static Vector operator -(Location a, Location b)
    {
        return new Vector(a._x - b._x, a._y - b._y);
    }

    public static Location operator +(Location l, Vector v)
    {
        return v.Apply((deltaX, deltaY) =>
            new Location(l._x + deltaX, l._y + deltaY));
    }

    private readonly int _x;
    private readonly int _y;
}

internal class Vector
{
    private int _deltaX;
    private int _deltaY;

    public Vector(int deltaX, int deltaY)
    {
        _deltaX = deltaX;
        _deltaY = deltaY;
    }

    public static Vector operator *(Vector v, int i)
    {
        return new Vector(v._deltaX * i, v._deltaY * i);
    }

    public TResult Apply<TResult>(Func<int, int, TResult> func)
    {
        return func(_deltaX, _deltaY);
    }
}
internal class ResonantCollinearity
{
    public static IEnumerable<Location> GetAntinodes(Location a, Location b)
    {
        yield return a + (a - b);
        yield return b + (b - a);
    }

    public static IEnumerable<Location> GetAntinodesPartTwo(Location l1, Location l2, int width, int height)
    {
        // Do we need to handle non-integer amount of vector intersecting with grid?
        var v = l2 - l1;
        var a = 0;
        while ((l1 + v * a).WithinArea(width, height))
        {
            yield return l1 + v * a;
            a++;
        }

        a = -1;
        while ((l1 + v * a).WithinArea(width, height))
        {
            yield return l1 + v * a;
            a--;
        }
    }

    public static (int width, int height, IEnumerable<Location[]> locationLists) ParseInput(string[] input)
    {
        var antennaLocationsByFreq = new Dictionary<char, List<Location>>();
        int width = input[0].Length;
        int height = string.IsNullOrEmpty(input[^1]) ? input.Length - 1 : input.Length;

        for (int y = 0; y < height; y++)
        {
            var rowChars = input[y].ToCharArray();
            for (int x = 0; x < rowChars.Length; x++)
            {
                if (rowChars[x] == '.' || rowChars[x] == '#')
                {
                    continue;
                }

                if (!antennaLocationsByFreq.TryGetValue(rowChars[x], out var locations))
                {
                    locations = new List<Location>();
                    antennaLocationsByFreq.Add(rowChars[x], locations);
                }

                locations.Add(new Location(x, y));
            }
        }

        return (width, height, antennaLocationsByFreq.Values.Select(locations => locations.ToArray()));
    }

    public static IEnumerable<(Location a, Location b)> GetLocationPairs(Location[] locations)
    {
        for (int a = 0; a < locations.Length; a++)
        for (int b = a + 1; b < locations.Length; b++)
        {
            yield return (locations[a], locations[b]);
        }
    }

    public static int CountUniqueAntinodes(int width, int height, IEnumerable<Location[]> antennaLocationsByFreq)
    {
        var antinodes = antennaLocationsByFreq
            .SelectMany(locations =>
                GetLocationPairs(locations)
                    //.SelectMany(pair => GetAntinodes(pair.a, pair.b).Where(l => l.WithinArea(width, height))));
                    .SelectMany(pair => GetAntinodesPartTwo(pair.a, pair.b, width, height)));

        return antinodes
            .DistinctBy(l => l.GetIndexWithinArea(width, height))
            .Count();
    }

    public static int PartOne()
    {
        var input = File.ReadAllLines(@"Day08\input.txt");
        var (width, height, antennaLocationsByFreq) = ParseInput(input);
        return CountUniqueAntinodes(width, height, antennaLocationsByFreq);
    }

}