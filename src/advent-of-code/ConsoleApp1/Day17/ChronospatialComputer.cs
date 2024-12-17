using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day17;

internal class ChronospatialComputer
{
    public static void PartOne()
    {
        var computer = new Computer(new byte[] { 2, 4, 1, 3, 7, 5, 4, 0, 1, 3, 0, 3, 5, 5, 3, 0 }, 51342988u, 0u, 0u);

        while (computer.PerformNextInstruction()) { }

        Console.WriteLine($"Outputs: {string.Join(',', computer.Outputs())}");
        Console.WriteLine("Complete");
    }
}

internal class Computer
{
    private const int A = 0;
    private const int B = 1;
    private const int C = 2;

    private readonly byte[] _program;
    private uint[] _registers;
    private int _instructionPointer;
    private readonly List<uint> _outputs = new();

    public Computer(byte[] program, uint registerA, uint registerB, uint registerC)
    {
        _program = program;
        _registers = new uint[] { registerA, registerB, registerC };
        _instructionPointer = 0;
    }

    public IEnumerable<uint> Outputs()
    {
        return _outputs;
    }

    public bool PerformNextInstruction()
    {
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
               _outputs.Add(Combo(operand) & 0x7u);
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

    public uint Combo(byte operand)
    {
        if (operand < 4)
        {
            return operand;
        }

        return _registers[operand - 4];
    }

    public uint[] GetRegisters()
    {
        return _registers;
    }
}