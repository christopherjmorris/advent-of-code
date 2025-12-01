using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day11
{
    internal class PlutonianPebbles
    {
        private readonly Dictionary<long, Dictionary<int, long>> _cache = new();

        public static void PartOne()
        {
            // We don't need to worry about preserving the order for part one
            var input = File.ReadAllText(@"Day11\input.txt");
            var stones = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse);

            Console.WriteLine(CountStonesAfterNGenerations(stones, 25));
        }

        public static void PartTwo()
        {
            // can't enumerate all the stones :(

            var input = File.ReadAllText(@"Day11\input.txt");
            var stones = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse);

            var pebbles = new PlutonianPebbles();
            var countStones = pebbles.CountStonesAfterNGenerationsRecursiveWithPruning(stones, 75);

            Console.WriteLine(countStones);
        }

        private long CountStonesAfterNGenerationsRecursiveWithPruning(IEnumerable<long> stones, int generations)
        {
            return stones.Sum(stone => CountSingleStoneAfterNGenerationsRecursiveWithPruning(stone, generations));
        }

        private long CountSingleStoneAfterNGenerationsRecursiveWithPruning(long stone, int generations)
        {
            // Terminate the recursion when there are no more generations
            if (generations == 0)
            {
                return 1;
            }

            if (!_cache.TryGetValue(stone, out var countByGeneration))
            {
                countByGeneration = new Dictionary<int, long>();
                _cache.Add(stone, countByGeneration);
            }

            // Prune the tree if we've already calculated this number of generations for the stone previously
            if (!countByGeneration.TryGetValue(generations, out var stoneCount))
            {
                // Else do the rules but recurse instead of simulating the automata, and cache the value
                if (stone == 0)
                {
                    stoneCount = CountSingleStoneAfterNGenerationsRecursiveWithPruning(1, generations - 1);
                }
                else
                {
                    var stoneAsString = stone.ToString();
                    var stoneLength = stoneAsString.Length;
                    if (stoneLength % 2 == 0)
                    {
                        var leftStone = long.Parse(stoneAsString.Substring(0, stoneLength / 2));
                        var rightStone = long.Parse(stoneAsString.Substring(stoneLength / 2));

                        stoneCount = CountSingleStoneAfterNGenerationsRecursiveWithPruning(leftStone, generations - 1)
                                     + CountSingleStoneAfterNGenerationsRecursiveWithPruning(rightStone,
                                         generations - 1);
                    }
                    else
                    {
                        var nextGen = stone * 2024;
                        if (nextGen < 0) { Console.WriteLine("OVERFLOW!");}
                        stoneCount =
                            CountSingleStoneAfterNGenerationsRecursiveWithPruning(nextGen, generations - 1);
                    }
                }

                countByGeneration.Add(generations, stoneCount);
            }

            return stoneCount;
        }

        private static int CountStonesAfterNGenerations(IEnumerable<long> stones, int generations)
        {
            var stoneList = new List<long>(stones);
            for (int generation = 0; generation < generations; generation++)
            {
                AdvanceOneGeneration(stoneList);
            }

            return stoneList.Count;
        }

        public static void AdvanceOneGeneration(List<long> stones)
        {
            for (var stoneIndex = 0; stoneIndex < stones.Count; stoneIndex++)
            {
                var currentStone = stones[stoneIndex];
                if (currentStone == 0)
                {
                    stones[stoneIndex] = 1;
                    continue;
                }

                var stoneAsString = currentStone.ToString();
                var stoneLength = stoneAsString.Length;
                if (stoneLength % 2 == 0)
                {
                    var leftStone = int.Parse(stoneAsString.Substring(0, stoneLength / 2));
                    var rightStone = int.Parse(stoneAsString.Substring(stoneLength / 2));

                    stones[stoneIndex] = leftStone;
                    stones.Insert(++stoneIndex, rightStone);

                    continue;
                }

                var newStone = currentStone * 2024;
                if (newStone < 0) { Console.WriteLine("OVERFLOW!");}
                stones[stoneIndex] = newStone;
            }
        }

    }
}
