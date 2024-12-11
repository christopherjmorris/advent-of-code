using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day11
{
    internal class PlutonianPebbles
    {
        public static void PartOne()
        {
            // We don't need to worry about preserving the order for part one
            var input = File.ReadAllText(@"Day11\input.txt");
            var stones = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse);

            Console.WriteLine(CountStonesAfterNGenerations(stones, 25));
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
