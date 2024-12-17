using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day17;

internal class ChronospatialComputer
{
    public static void PartOne()
    {
        var computer = new Computer(new byte[] { 2, 4, 1, 3, 7, 5, 4, 0, 1, 3, 0, 3, 5, 5, 3, 0 }, 51342988L, 0L, 0L);

        while (computer.PerformNextInstruction()) { }

        Console.WriteLine();
        Console.WriteLine("Complete");
    }
}

internal class Computer
{
    private const int A = 0;
    private const int B = 1;
    private const int C = 2;

    private readonly byte[] _program;
    private long[] _registers;
    private int _instructionPointer;

    public Computer(byte[] program, long registerA, long registerB, long registerC)
    {
        _program = program;
        _registers = new long[] { registerA, registerB, registerC };
        _instructionPointer = 0;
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
                _registers[A] /= (long)Math.Pow(2, Combo(operand));
                break;
            case 1: // bxl
                _registers[B] ^= operand;
                break;
            case 2: // bst
                _registers[B] = Combo(operand) & 0x7;
                break;
            case 3: // jnz
                if (_registers[A] != 0)
                {
                    _instructionPointer = operand;
                    return true;
                }

                break;
            case 4: // bxc
                _registers[B] ^= _registers[C];
                break;
            case 5: // out
                Console.Write($"{Combo(operand)},");
                break;
            case 6: // bdv
                _registers[B] = _registers[A] / (long)Math.Pow(2, Combo(operand));
                break;
            case 7: // cdv
                _registers[C] = _registers[A] / (long)Math.Pow(2, Combo(operand));
                break;
        }

        _instructionPointer += 2;
        return true;
    }

    public long Combo(byte operand)
    {
        if (operand < 4)
        {
            return operand;
        }

        return _registers[operand - 4];
    }
}