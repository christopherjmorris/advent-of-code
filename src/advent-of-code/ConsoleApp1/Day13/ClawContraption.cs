using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp1.Day13;

internal record ClawMachineInput(BigInteger TargetX, BigInteger TargetY, BigInteger ButtonAX, BigInteger ButtonAY, BigInteger ButtonBX, BigInteger ButtonBY);

internal class ClawContraption
{
    public static void PartOne()
    {
        var machines = ParseInput(File.ReadAllLines(@"Day13\input.txt"));

        var cost = machines
            .SelectMany(MinimumCost)
            .Sum();
        Console.WriteLine($"Minimum cost: {cost}");
    }

    public static void PartTwo()
    {
        var machines = ParseInput(File.ReadAllLines(@"Day13\input.txt"))
            .Select(CorrectUnits)
            .Take(20)
            ;
            

        
        var cost = machines
            .SelectMany(MinimumCostPartTwo)
            .Sum();

        Console.WriteLine($"Minimum cost: {cost}");
    }

    public static ClawMachineInput CorrectUnits(ClawMachineInput input)
    {
        return new ClawMachineInput(
            input.TargetX + 10000000000000L,
            input.TargetY + 10000000000000L,
            input.ButtonAX,
            input.ButtonAY,
            input.ButtonBX,
            input.ButtonBY
        );
    }
    public static IEnumerable<ClawMachineInput> ParseInput(string[] input)
    {
        var regexA = new Regex(@"Button A: X\+(\d+), Y\+(\d+)");
        var regexB = new Regex(@"Button B: X\+(\d+), Y\+(\d+)");
        var regexPrize = new Regex(@"Prize: X=(\d+), Y=(\d+)");

        var buttonAX = 0;
        var buttonAY = 0;
        var buttonBX = 0;
        var buttonBY = 0;
        var targetX = 0;
        var targetY = 0;
        foreach (var line in input)
        {
            if (regexA.IsMatch(line))
            {
                var match = regexA.Match(line);
                buttonAX = int.Parse(match.Groups[1].Value);
                buttonAY = int.Parse(match.Groups[2].Value);
            }
            if (regexB.IsMatch(line))
            {
                var match = regexB.Match(line);
                buttonBX = int.Parse(match.Groups[1].Value);
                buttonBY = int.Parse(match.Groups[2].Value);
            }
            if (regexPrize.IsMatch(line))
            {
                var match = regexPrize.Match(line);
                targetX = int.Parse(match.Groups[1].Value);
                targetY = int.Parse(match.Groups[2].Value);

                yield return new ClawMachineInput(targetX, targetY, buttonAX, buttonAY, buttonBX, buttonBY);
            }
        }
    }


    public static IEnumerable<long> MinimumCostPartTwo(ClawMachineInput machine, int index)
    {
        //var numberOfAPresses = (machine.ButtonBX * machine.TargetY - machine.ButtonBY * machine.TargetX) /
        //                       (machine.ButtonBX * machine.ButtonAY - machine.ButtonBY * machine.ButtonAX);

        
        var numberOfBPresses = (machine.ButtonAX * machine.TargetY - machine.ButtonAY * machine.TargetX) /
                               (machine.ButtonAX * machine.ButtonBY - machine.ButtonAY * machine.ButtonBX);

        var divisor = machine.ButtonAX * machine.ButtonBY - machine.ButtonAY * machine.ButtonBX;
        var topPartForgotWhatItsCalled = machine.ButtonAX * machine.TargetY - machine.ButtonAY * machine.TargetX;




        var alternativeAPressCount = (machine.TargetX - numberOfBPresses * machine.ButtonBX) / machine.ButtonAX;

        if (0 <= alternativeAPressCount
            || 0 <= numberOfBPresses
            || alternativeAPressCount * machine.ButtonAX + numberOfBPresses * machine.ButtonBX == machine.TargetX
            || alternativeAPressCount * machine.ButtonAY + numberOfBPresses * machine.ButtonBY == machine.TargetY)
        {
            Console.WriteLine("Machine {0} not possible", index);
            yield break;
        }
        //Debug.Assert(0 <= numberOfAPresses, "Number of A presses was negative!");
        //Debug.Assert(0 <= numberOfBPresses, "Number of B presses was negative!");
        ////Debug.Assert(numberOfAPresses * machine.ButtonAX + numberOfBPresses * machine.ButtonBX == machine.TargetX, "Did not match x-coordinate of target");
        ////Debug.Assert(numberOfAPresses * machine.ButtonAY + numberOfBPresses * machine.ButtonBY == machine.TargetY, "Did not match y-coordinate of target");

        //Debug.Assert(alternativeAPressCount * machine.ButtonAX + numberOfBPresses * machine.ButtonBX == machine.TargetX, "Did not match x-coordinate of target");
        //Debug.Assert(alternativeAPressCount * machine.ButtonAY + numberOfBPresses * machine.ButtonBY == machine.TargetY, "Did not match y-coordinate of target");

        var cost = alternativeAPressCount * 3 + numberOfBPresses;
        Console.WriteLine("Machine {0} cost: {1}", index, cost);
        yield return (long)cost;
    }

    public static IEnumerable<long> MinimumCost(ClawMachineInput machine)
    {
        long? minCost = null;
        long aPressCount = -1;
        while (true)
        {
            aPressCount += 1;

            // HAve the a presses so far exceeded the minimum cost already found?
            if (minCost.HasValue && minCost < aPressCount * 3)
            {
                break;
            }

            var remainingX = machine.TargetX - aPressCount * machine.ButtonAX;
            var remainingY = machine.TargetY - aPressCount * machine.ButtonAY;

            if (remainingX < 0 || remainingY < 0)
            {
                // have gone beyond the target point, can exit the loop
                break;
            }

            if (remainingX % machine.ButtonBX != 0 || remainingY % machine.ButtonBY != 0)
            {
                // can't have an integer number of button b presses to reach the target from here
                // try the next number of A presses
                continue;
            }

            var bPressesToLineUpX = remainingX / machine.ButtonBX;
            var bPressesToLineUpY = remainingY / machine.ButtonBY;
            if (bPressesToLineUpX != bPressesToLineUpY)
            {
                // different number of B presses required to line up X and Y
                // try the next number of A presses
                continue;
            }

            var thisCombinationCost = 3 * aPressCount + bPressesToLineUpX;

            minCost = minCost.HasValue ? Math.Min(minCost.Value, (long)thisCombinationCost) : (long)thisCombinationCost;
        }

        if (minCost.HasValue)
        {
            yield return minCost.Value;
        }
    }

}