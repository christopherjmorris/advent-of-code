using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day13
{
    internal class ClawContraptionTests
    {
        [Test]
        public void Test_ExampleOne()
        {
            // Button A: X+94, Y+34
            // Button B: X+22, Y+67
            // Prize: X=8400, Y=5400
            var cost = ClawContraption.MinimumCost(new ClawMachineInput(8400, 5400, 94, 34, 22, 67));
            // Min cost should be A*80, B*40 = 280
            Assert.That(cost.Single(), Is.EqualTo(280));
        }

        [Test]
        public void ParseInput()
        {
            var input = new[]
            {
                "Button A: X+94, Y+34",
                "Button B: X+22, Y+67",
                "Prize: X=8400, Y=5400",
                "",
                "Button A: X+26, Y+66",
                "Button B: X+67, Y+21",
                "Prize: X=12748, Y=12176",
                "",
                "Button A: X+17, Y+86",
                "Button B: X+84, Y+37",
                "Prize: X=7870, Y=6450",
                "",
                "Button A: X+69, Y+23",
                "Button B: X+27, Y+71",
                "Prize: X=18641, Y=10279",
                ""
            };
            var machines = ClawContraption.ParseInput(input).ToArray();

            Assert.That(machines, Has.Length.EqualTo(4));
        }

        [Test]
        public void MinCost_ExampleTwo()
        {
            //Button A: X + 26, Y + 66
            //Button B: X + 67, Y + 21
            //Prize: X = 12748, Y = 12176
            var cost = ClawContraption.MinimumCost(new ClawMachineInput(12748, 12176, 26, 66, 67, 21));
            // No solution, should return empty enumerable
            Assert.That(cost, Is.Empty);
        }

        [Test]
        public void Test_ExampleThree()
        {
            // Button A: X+17, Y+86
            // Button B: X + 84, Y + 37
            // Prize: X = 7870, Y = 6450
            var cost = ClawContraption.MinimumCost(new ClawMachineInput(7870, 6450, 17, 86, 84, 37));
            // Min cost should be A*38, B*86 = 200
            Assert.That(cost.Single(), Is.EqualTo(200));
        }
    }
}
