using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Day17;

internal class ChronospatialComputerTests
{
    [Test]
    public void ExampleOne()
    {
        var computer = new Computer(new byte []{2, 6}, 0u, 0u, 9u);
        computer.PerformNextInstruction(out _);
        Assert.That(computer.GetRegisters()[1], Is.EqualTo(1));
    }


    [Test]
    public void ExampleTwo()
    {
        var computer = new Computer(new byte[] { 5, 0, 5, 1, 5, 4 }, 10u, 0u, 9u);
        while (computer.PerformNextInstruction(out _)) {}
        Assert.That(computer.Outputs(), Is.EqualTo(new uint[] {0u, 1u, 2u }));
    }
}