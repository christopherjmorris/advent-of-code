using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day03
{
    internal class MullItOver
    {
        public static int RunProgram()
        {
            var input = File.ReadAllText(@"Day03\day03input.txt");
            return FindMuls(input)
                .Select(mul => mul.left * mul.right)
                .Sum();
        }

        public static int RunProgramWithConditionals()
        {
            var input = File.ReadAllText(@"Day03\day03input.txt");
            return ExecuteProgramWithConditionals(input);
        }

        public static int ExecuteProgramWithConditionals(string input)
        {
            var context = new ProgramContext();
            foreach (var instruction in FindInstructionSource(input).SelectMany(CompileSource))
            {
                instruction.Execute(context);
            }
            return context.RunningTotal;
        }

        public static IEnumerable<(int left, int right)> FindMuls(string input)
        {
            var mulRegex = new Regex(@"mul\((\d+),(\d+)\)");
            //var mulRegex = new Regex(@"mul\([0-9]+,[0-9]+\)");

            var result = mulRegex.Match(input);
            while (result.Success)
            {
                var left = int.Parse(result.Groups[1].Value);
                var right = int.Parse(result.Groups[2].Value);

                yield return (left, right);

                result = result.NextMatch();
            }
        }

        public static IEnumerable<Instruction> CompileSource(Match instructionSource)
        {
            if (instructionSource.Groups[2].Value == "mul")
            {
                yield return new MulInstruction(int.Parse(instructionSource.Groups[3].Value),
                    int.Parse(instructionSource.Groups[4].Value));
            }
            else if (instructionSource.Groups[6].Value == "do")
            {
                yield return new DoInstruction();
            }
            else if (instructionSource.Groups[8].Value == "don't")
            {
                yield return new DontInstruction();
            }
        }

        public static IEnumerable<Match> FindInstructionSource(string program)
        {
            var mulRegex = new Regex(@"((mul)\((\d+),(\d+)\))|((do)\(\))|((don't)\(\))");

            var result = mulRegex.Match(program);
            while (result.Success)
            {
                
                yield return result;

                result = result.NextMatch();
            }
        }
    }

    public class ProgramContext
    {
        public bool MulEnabled { get; set; } = true;
        public int RunningTotal { get; set; } = 0;
    }

    public interface Instruction
    {
        public void Execute(ProgramContext context);
    }

    public class DoInstruction : Instruction
    {
        public void Execute(ProgramContext context)
        {
            context.MulEnabled = true;
        }
    }
    public class DontInstruction : Instruction
    {
        public void Execute(ProgramContext context)
        {
            context.MulEnabled = false;
        }
    }
    public class MulInstruction : Instruction
    {
        private int _left;
        private int _right;

        public MulInstruction(int left, int right)
        {
            _left = left;
            _right = right;
        }

        public void Execute(ProgramContext context)
        {
            if (context.MulEnabled)
            {
                context.RunningTotal += _left * _right;
            }
        }
    }

}
