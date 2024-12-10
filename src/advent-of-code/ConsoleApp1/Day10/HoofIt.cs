using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day10
{
    internal class HoofIt
    {
        public static int PartOne()
        {
            var map = Grid.ParseFromFile(@"Day10\input.txt");

            return FindTrailendsAccessibleFromTrailheads(map);
        }

        public static int FindTrailendsAccessibleFromTrailheads(Grid map)
        {
            Dictionary<int, int[]> trailendsAccessible = new ();
            string trail = "0123456789";
            // First off mark all the trail ends as accessible from themselves
            map.ForeachLocation((x, y, elevation) =>
            {
                if (elevation.SequenceEqual(trail.AsSpan(9, 1)))
                {
                    var index = map.IndexFromCoord(x, y);
                    trailendsAccessible.Add(index, [index]);
                }
            });

            for (var targetElevation = 8; targetElevation > 0; targetElevation--)
            {
                map.ForeachLocation((x, y, currentElevation) =>
                {
                    if (currentElevation.SequenceEqual(trail.AsSpan(targetElevation, 1)))
                    {
                        var accessibleFromHere = map
                            .SelectManyFromEachAdjacent(x, y, (neighbourX, neighbourY, neighbourElevation) =>
                            {
                                if (neighbourElevation.SequenceEqual(trail.AsSpan(targetElevation + 1, 1))
                                    && trailendsAccessible.TryGetValue(map.IndexFromCoord(neighbourX, neighbourY),
                                        out var trailendsAccessibleFromNeighbour))
                                {
                                    return trailendsAccessibleFromNeighbour;
                                }

                                return Enumerable.Empty<int>();
                            })
                            .Distinct()
                            .ToArray();
                        if (accessibleFromHere.Length > 0)
                        {
                            trailendsAccessible.Add(map.IndexFromCoord(x, y), accessibleFromHere);
                        }
                    }
                });
            }

            var runningTotal = 0;
            map.ForeachLocation((x, y, elevation) =>
            {
                if (elevation.SequenceEqual(trail.AsSpan(0, 1)))
                {
                    runningTotal += map
                        .SelectManyFromEachAdjacent(x, y, (neighbourX, neighbourY, neighbourElevation) =>
                        {
                            if (neighbourElevation.SequenceEqual(trail.AsSpan(1, 1))
                                && trailendsAccessible.TryGetValue(map.IndexFromCoord(neighbourX, neighbourY),
                                    out var trailendsAccessibleFromNeighbour))
                            {
                                return trailendsAccessibleFromNeighbour;
                            }

                            return Enumerable.Empty<int>();
                        })
                        .Distinct()
                        .Count();
                }
            });

            return runningTotal;
        }
    }



    public class Grid
    {
        private readonly string[] _input;
        private readonly int _width;
        private readonly int _height;

        public static Grid ParseFromFile(string path)
        {
            return ParseFromStringArray(File.ReadAllLines(path));
        }

        public static Grid ParseFromStringArray(string[] lines)
        {
            var width = lines[0].Length;
            var height = string.IsNullOrEmpty(lines[^1]) ? lines.Length - 1 : lines.Length; // don't include the possible empty line at the end
            return new Grid(lines, width, height);
        }

        private Grid(string[] input, int width, int height)
        {
            _input = input;
            _width = width;
            _height = height;
        }

        public int IndexFromCoord(int x, int y)
        {
            return y * _width + x;
        }


        public void ForeachLocation(Action<int, int, ReadOnlySpan<char>> action)
        {
            for (int y = 0; y < _height; y++)
            for (int x = 0; x < _width; x++)
            {
                action(x, y, GetAt(x, y));
            }
        }

        public IEnumerable<T> SelectManyFromEachAdjacent<T>(int x, int y, Func<int, int, ReadOnlySpan<char>, IEnumerable<T>> func)
        {
            return GetAdjacents(x, y)
                .SelectMany(neighbour => func(neighbour.Item1, neighbour.Item2, GetAt(neighbour.Item1, neighbour.Item2)));
        }

        private IEnumerable<(int, int)> GetAdjacents(int x, int y)
        {
            if (0 < x)
            {
                yield return (x - 1, y);
            }

            if (x + 1 < _width)
            {
                yield return (x + 1, y);
            }

            if (0 < y)
            {
                yield return (x, y - 1);
            }

            if (y + 1 < _height)
            {
                yield return (x, y + 1);
            }
        }



        public ReadOnlySpan<char> GetAt(int x, int y)
        {
            return _input[y].AsSpan(x, 1);
        }
    }
}
