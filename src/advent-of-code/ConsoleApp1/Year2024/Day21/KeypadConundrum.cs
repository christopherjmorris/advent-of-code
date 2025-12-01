using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day21
{
    internal class KeypadConundrum
    {
        public static void PartOne()
        {
            Console.WriteLine("Day 21 Part 1");
            var robot = BuildRobotPartOne();

            var complexitySum = 0L;
            var codes = new string[] {"286A", "974A", "189A", "802A", "805A"};
            foreach (var code in codes)
            {
                complexitySum += GetComplexity(code, robot);
            }

            Console.WriteLine($"Total complexity: {complexitySum}");
        }

        public static void PartTwo()
        {
            Console.WriteLine("Day 21 Part 2");
            var robot = BuildRobotPartTwo();

            var complexitySum = 0L;
            var codes = new string[] { "286A", "974A", "189A", "802A", "805A" };
            foreach (var code in codes)
            {
                complexitySum += GetComplexity(code, robot);
            }

            Console.WriteLine($"Total complexity: {complexitySum}");
        }

        private static RobotNumericKeypadPusher BuildRobotPartOne()
        {
            return new RobotNumericKeypadPusher(
                new RobotDirectionalKeypadPusher(
                    new RobotDirectionalKeypadPusher(
                        new HumanDirectionalKeypadPusher())));
        }

        private static RobotNumericKeypadPusher BuildRobotPartTwo()
        {
            IKeypadPusher previous = new HumanDirectionalKeypadPusher();
            for (int i = 0; i < 25; i++)
            {
                previous = new RobotDirectionalKeypadPusher(previous);
            }

            return new RobotNumericKeypadPusher(previous);
        }

        public static long GetComplexity(string code, RobotNumericKeypadPusher robot)
        {
            var shortestSequence = robot.GetLengthOfSequence(code.ToCharArray());
            var numeric = int.Parse(code.Substring(0, code.Length - 1));
            var complexity = shortestSequence * numeric;

            Console.WriteLine($"{code} : sequence {shortestSequence}; numeric {numeric} : complexity {complexity}");
            return complexity;
        }
    }

    
    class RobotDirectionalKeypadPusher : RobotKeypadPusher
    {
        private Dictionary<char, (int x, int y)> _buttonLocations = new()
        {
            { '^', (1, 0) },
            { 'A', (2, 0) },
            { '<', (0, 1) },
            { 'v', (1, 1) },
            { '>', (2, 1) }
        };

        public RobotDirectionalKeypadPusher(IKeypadPusher controller) : base(controller)
        {
        }

        public override IEnumerable<char[]> GetPossibleMovesBetween(char destination, char start)
        {
            var destinationCoord = _buttonLocations[destination];
            var startCoord = _buttonLocations[start];

            var horizontalDistance = Math.Abs(destinationCoord.x - startCoord.x);
            var horizontalDirectionIsLeft = destinationCoord.x < startCoord.x;

            var verticalDistance = Math.Abs(destinationCoord.y - startCoord.y);
            var verticalDirectionIsUp = destinationCoord.y < startCoord.y;

            if (horizontalDistance == 0)
            {
                // no sideways movement
                if (verticalDistance == 0)
                {
                    // no vertical movement
                    yield return ['A'];
                }
                else
                {
                    yield return Enumerable.Repeat(verticalDirectionIsUp ? '^' : 'v', verticalDistance)
                        .Concat(Enumerable.Repeat('A', 1))
                        .ToArray();
                }
            }
            else
            {
                if (verticalDistance == 0)
                {
                    yield return Enumerable.Repeat(horizontalDirectionIsLeft ? '<' : '>', horizontalDistance)
                        .Concat(Enumerable.Repeat('A', 1))
                        .ToArray();
                }
                else
                {
                    // Need to go horizontal/vertical first, then vertical/horizontal
                    // UNLESS that would take us through (0,0)

                    if (!(destinationCoord.x == 0 && startCoord.y == 0))
                    {
                        // can go horizontally first
                        yield return Enumerable.Repeat(horizontalDirectionIsLeft ? '<' : '>', horizontalDistance)
                            .Concat(Enumerable.Repeat(verticalDirectionIsUp ? '^' : 'v', verticalDistance))
                            .Concat(Enumerable.Repeat('A', 1))
                            .ToArray();
                    }

                    if (!(destinationCoord.y == 0 && startCoord.x == 0))
                    {
                        // can go vertically first
                        yield return Enumerable.Repeat(verticalDirectionIsUp ? '^' : 'v', verticalDistance)
                            .Concat(Enumerable.Repeat(horizontalDirectionIsLeft ? '<' : '>', horizontalDistance))
                            .Concat(Enumerable.Repeat('A', 1))
                            .ToArray();
                    }
                }
            }
        }
    }

    class RobotNumericKeypadPusher : RobotKeypadPusher
    {
        private Dictionary<char, (int x, int y)> _buttonLocations = new()
        {
            { '7', (0, 0) },
            { '8', (1, 0) },
            { '9', (2, 0) },
            { '4', (0, 1) },
            { '5', (1, 1) },
            { '6', (2, 1) },
            { '1', (0, 2) },
            { '2', (1, 2) },
            { '3', (2, 2) },
            { '0', (1, 3) },
            { 'A', (2, 3) }
        };

        public RobotNumericKeypadPusher(IKeypadPusher controller) : base(controller)
        {
        }

        public override IEnumerable<char[]> GetPossibleMovesBetween(char destination, char start)
        {
            var destinationCoord = _buttonLocations[destination];
            var startCoord = _buttonLocations[start];

            var horizontalDistance = Math.Abs(destinationCoord.x - startCoord.x);
            var horizontalDirectionIsLeft = destinationCoord.x < startCoord.x;

            var verticalDistance = Math.Abs(destinationCoord.y - startCoord.y);
            var verticalDirectionIsUp = destinationCoord.y < startCoord.y;

            if (horizontalDistance == 0)
            {
                // no sideways movement
                if (verticalDistance == 0)
                {
                    // no vertical movement
                    yield return ['A'];
                }
                else
                {
                    yield return Enumerable.Repeat(verticalDirectionIsUp ? '^' : 'v', verticalDistance)
                        .Concat(Enumerable.Repeat('A', 1))
                        .ToArray();
                }
            }
            else
            {
                if (verticalDistance == 0)
                {
                    yield return Enumerable.Repeat(horizontalDirectionIsLeft ? '<' : '>', horizontalDistance)
                        .Concat(Enumerable.Repeat('A', 1))
                        .ToArray();
                }
                else
                {
                    // Need to go horizontal/vertical first, then vertical/horizontal
                    // UNLESS that would take us through (0,3)

                    if (!(destinationCoord.x == 0 && startCoord.y == 3))
                    {
                        // can go horizontally first
                        yield return Enumerable.Repeat(horizontalDirectionIsLeft ? '<' : '>', horizontalDistance)
                            .Concat(Enumerable.Repeat(verticalDirectionIsUp ? '^' : 'v', verticalDistance))
                            .Concat(Enumerable.Repeat('A', 1))
                            .ToArray();
                    }

                    if (!(destinationCoord.y == 3 && startCoord.x == 0))
                    {
                        // can go vertically first
                        yield return Enumerable.Repeat(verticalDirectionIsUp ? '^' : 'v', verticalDistance)
                            .Concat(Enumerable.Repeat(horizontalDirectionIsLeft ? '<' : '>', horizontalDistance))
                            .Concat(Enumerable.Repeat('A', 1))
                            .ToArray();
                    }
                }
            }
        }
    }

    abstract class RobotKeypadPusher : IKeypadPusher
    {
        private readonly Dictionary<(char, char), long> _cache = new();
        private IKeypadPusher _controller;

        public RobotKeypadPusher(IKeypadPusher controller)
        {
            _controller = controller;
        }

        public long GetLengthOfShortestSequenceToPress(char toPress, char? lastPressed)
        {
            var last = lastPressed ?? 'A';
            
            if (_cache.TryGetValue((toPress, last), out var shortestSequence))
            {
                return shortestSequence;
            }

            var shortestLength = GetPossibleMovesBetween(toPress, last)
                .Select(_controller.GetLengthOfSequence)
                .OrderBy(sequenceLength => sequenceLength)
                .First();

            _cache.Add((toPress, last), shortestLength);
            return shortestLength;
        }

        public abstract IEnumerable<char[]> GetPossibleMovesBetween(char destination, char start);

        public long GetLengthOfSequence(char[] presses)
        {
            long length = 0;

            for (int press = 0; press < presses.Length; press++)
            {
                length += GetLengthOfShortestSequenceToPress(presses[press], press > 0 ? presses[press - 1] : null);
            }

            return length;
        }
    }

    class HumanDirectionalKeypadPusher : IKeypadPusher
    {
        public long GetLengthOfSequence(char[] presses)
        {
            return presses.Length;
        }

    }

    internal interface IKeypadPusher
    {
        long GetLengthOfSequence(char[] presses);
    }
}
