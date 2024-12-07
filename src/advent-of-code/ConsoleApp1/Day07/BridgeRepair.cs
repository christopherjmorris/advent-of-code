using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day07
{
    internal class BridgeRepair
    {
        public static long SumPossibleTargets(string[] inputs)
        {
            var eliminated = 0;
            var confirmed = 0;
            long runningTotal = 0;
            foreach (var input in inputs)
            {
                var (target, operands) = ParseLine(input);
                var possible = IsPossible(target, operands);
                if (possible)
                {
                    confirmed++;
                    runningTotal += target;
                }
                else
                {
                    eliminated++;
                }
            }

            Console.WriteLine("Confirmed: {0}", confirmed);
            Console.WriteLine("Eliminated: {0}", eliminated);
            return runningTotal;
        }
        public static (long target, long[] operands) ParseLine(string input)
        {
            var split = input.Split(':');
            var target = long.Parse(split[0]);
            var operands = split[1]
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(long.Parse)
                .ToArray();

            return (target, operands);
        }

        public static bool IsPossible(long target, long[] operands)
        {
            var runningTotals = Enumerable.Repeat(operands[0], 1);

            for (int i = 1; i < operands.Length; i++)
            {
                runningTotals = IncludeNextOperand(operands[i], runningTotals, target);
            }

            return runningTotals.Any(t => t == target);



            //// try and eliminate early by seeing whether we can even reach the value:
            //var range = GetExtremeResults(operands);
            //if (target < range.Min || range.Max < target)
            //{
            //    return false;
            //}

            //if (range.Min == target || range.Max == target)
            //{
            //    return true;
            //}

            //return null;
        }

        public static IEnumerable<long> IncludeNextOperand(long operand, IEnumerable<long> possibleTotals, long target)
        {
            return possibleTotals
                .SelectMany(total => Consider(operand, total, target))
                .Distinct();
        }

        public static IEnumerable<long> Consider(long currentTotal, long nextOperand, long target)
        {
            var add = currentTotal + nextOperand;
            var mul = currentTotal * nextOperand;

            if (add <= target) { yield return add; }
            if (mul <= target) { yield return mul; }
        }

        public static (long Min, long Max) GetExtremeResults(long[] operands)
        {
            long runningMaxTotal = operands[0];
            long runningMinTotal = operands[0];

            for (int i = 1; i < operands.Length; i++)
            {
                if (runningMaxTotal == 1 || operands[i] == 1)
                {
                    runningMaxTotal += operands[i];
                    runningMinTotal *= operands[i];
                }
                else
                {
                    runningMaxTotal *= operands[i];
                    runningMinTotal += operands[i];
                }
            }

            return (runningMinTotal, runningMaxTotal);
        }

    }
}
