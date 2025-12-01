using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day17;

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

    [TestCase(2024u, false)]
    [TestCase(117440u, true)]
    public void OutputsSelfChecker_ExampleOne(ulong initialRegisterA, bool expectedOutcome)
    {
        var program = new byte[] { 0, 3, 5, 4, 3, 0 };

        Assert.That(ChronospatialComputer.CheckIfProgramOutputsSelf(program, initialRegisterA, out _), Is.EqualTo(expectedOutcome));
    }

    [TestCase(0xF6B75AB28CB1F4BuL)]
    [TestCase(0x75AB28CB1F4BuL)]
    public void CheckPartTwo(ulong initialRegisterA)
    {
        var inputProgram = new byte[] { 2, 4, 1, 3, 7, 5, 4, 0, 1, 3, 0, 3, 5, 5, 3, 0 };

        var checkIfProgramOutputsSelf = ChronospatialComputer.CheckIfProgramOutputsSelf(inputProgram, initialRegisterA, out var computer);

        TestContext.Progress.WriteLine($"Output: {string.Join(',', computer.Outputs())}");
        Assert.That(checkIfProgramOutputsSelf, Is.True);
    }

    [Test]
    public void CalculateInitialRegister_PartTwo()
    {
        var inputProgram = new byte[] { 2, 4, 1, 3, 7, 5, 4, 0, 1, 3, 0, 3, 5, 5, 3, 0 };

        var registers = new List<ulong>();
        var tryCalculateInitialRegister = ChronospatialComputer.TryCalculateInitialRegister(inputProgram, 0uL, registers, out var initialRegisterA);
        Assert.That(tryCalculateInitialRegister, Is.True);
        //Assert.That(initialRegisterA, Is.EqualTo(117440uL));

        var computer = new Computer(inputProgram, initialRegisterA, 0uL, 0uL);
        while (computer.PerformNextInstruction(out _)) { }
        Assert.That(computer.Outputs(), Is.EqualTo(inputProgram));
        TestContext.Progress.WriteLine($"Initial Register: {initialRegisterA}");

    }

}