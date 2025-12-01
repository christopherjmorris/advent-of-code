using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day17;

internal class ChronospatialComputer
{
    public static void PartOne()
    {
        var computer = new Computer(new byte[] { 2, 4, 1, 3, 7, 5, 4, 0, 1, 3, 0, 3, 5, 5, 3, 0 }, 51342988uL, 0uL, 0uL);

        while (computer.PerformNextInstruction(out _)) { }

        Console.WriteLine($"Outputs: {string.Join(',', computer.Outputs())}");
        Console.WriteLine("Complete");
    }

    public static void PartTwo()
    {
        var inputProgram = new byte[] { 2, 4, 1, 3, 7, 5, 4, 0, 1, 3, 0, 3, 5, 5, 3, 0 };

        var possibleStartingValues = new List<ulong>();
        TryCalculateInitialRegister(inputProgram, 0uL, possibleStartingValues, out var initialRegisterA);

        foreach (var possibleStartingValue in possibleStartingValues)
        {
            Console.WriteLine($"Register A: {possibleStartingValue}");
        }
        
    }

    public static bool TryCalculateInitialRegister(byte[] inputProgram, ulong startingRegisterA, List<ulong> possibleStartingValues, 
        out ulong initialRegisterA)
    {
        if (inputProgram.Length == 0)
        {
            possibleStartingValues.Add(startingRegisterA);
            initialRegisterA = startingRegisterA;
            return true;
        }

        for (ulong candidate = startingRegisterA == 0uL ? 1uL : 0uL;  candidate < 8; candidate++)
        {
            var candidateRegisterA = startingRegisterA << 3;
            candidateRegisterA += candidate;

            int shift = (int)candidate ^ 0b011;
            ulong storedInC = candidateRegisterA >> shift & 0b111uL;
            var output = candidate ^ storedInC;
            if (inputProgram[^1] == output)
            {
               

                var remainingProgram = new byte[inputProgram.Length - 1];
                Array.Copy(inputProgram, remainingProgram, remainingProgram.Length);
                if (TryCalculateInitialRegister(remainingProgram, candidateRegisterA, possibleStartingValues, out initialRegisterA))
                {
                    //initialRegisterA = candidateRegisterA;
                    return true;
                }
            }
        }

        initialRegisterA = ulong.MaxValue;
        //return true;
        return false;
    }

    public static bool CheckIfProgramOutputsSelf(byte[] inputProgram, ulong initialRegisterA, out Computer computer)
    {
        bool solved = false;
        computer = new Computer(inputProgram, initialRegisterA, 0u, 0u);
        var outputs = computer.Outputs();

        var keepRunning = true;
        while (keepRunning)
        {
            keepRunning = computer.PerformNextInstruction(out var didOutput);

            //if (didOutput)
            //{
            //    if (outputs.Count > inputProgram.Length)
            //    {
            //        keepRunning = false;
            //    }

            //    if (outputs[^1] != inputProgram[outputs.Count - 1])
            //    {
            //        keepRunning = false;
            //    }
            //}
        }

        if (outputs.SequenceEqual(inputProgram))
        {
            Console.WriteLine($"Register A: {initialRegisterA}");
            solved = true;
        }

        return solved;
    }
}

internal class Computer
{
    private const int A = 0;
    private const int B = 1;
    private const int C = 2;

    private readonly byte[] _program;
    private readonly ulong[] _registers;
    private int _instructionPointer;
    private readonly List<byte> _outputs = new();

    public Computer(byte[] program, ulong registerA, ulong registerB, ulong registerC)
    {
        _program = program;
        _registers = new ulong[] { registerA, registerB, registerC };
        _instructionPointer = 0;
    }

    public List<byte> Outputs()
    {
        return _outputs;
    }

    public bool PerformNextInstruction(out bool didOutput)
    {
        didOutput = false;
        if (_program.Length < _instructionPointer + 1)
        {
            return false;
        }
        var opcode = _program[_instructionPointer];
        var operand = _program[_instructionPointer + 1];

        switch (opcode)
        {
            case 0: // adv
                _registers[A] >>= (int)Combo(operand);
                DebugState("adv", true, operand);
                break;
            case 1: // bxl
                _registers[B] ^= operand;
                DebugState("bxl", false, operand);
                break;
            case 2: // bst
                _registers[B] = Combo(operand) & 0x7u;
                DebugState("bst", true, operand);
                break;
            case 3: // jnz
                if (_registers[A] != 0)
                {
                    _instructionPointer = operand;
                    DebugState("jnz", false, operand);
                    return true;
                }
                DebugState("jnz", false, operand);
                break;
            case 4: // bxc
                _registers[B] ^= _registers[C];
                DebugState("bxc", false, operand);
                break;
            case 5: // out
               _outputs.Add((byte)(Combo(operand) & 0x7u));
               didOutput = true;
               DebugState("out", true, operand);
                break;
            case 6: // bdv
                _registers[B] = _registers[A] >> (int)Combo(operand);
                DebugState("bdv", true, operand);
                break;
            case 7: // cdv
                _registers[C] = _registers[A] >> (int)Combo(operand);
                DebugState("cdv", true, operand);
                break;
        }

        _instructionPointer += 2;
        return true;
    }

    private void DebugState(string opcodeName, bool isComboOperand, byte operand)
    {
        var operandName = isComboOperand && operand > 3
            ? $"Register {(operand == 4 ? "A" : operand == 5 ? "B" : operand == 6 ? "C" : "X")}"
            : operand.ToString();
        Debug.WriteLine($"{opcodeName} operand: {operandName}");
        Debug.WriteLine($"- RegisterA: {_registers[A]:X8} = {_registers[A]}");
        Debug.WriteLine($"- RegisterB: {_registers[B]:X8} = {_registers[B]}");
        Debug.WriteLine($"- RegisterC: {_registers[C]:X8} = {_registers[C]}");
    }

    public ulong Combo(byte operand)
    {
        if (operand < 4)
        {
            return operand;
        }

        return _registers[operand - 4];
    }

    public ulong[] GetRegisters()
    {
        return _registers;
    }
}