using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Structures;

namespace ConsoleApp1.Year2024.Day15;

internal class WarehouseWoes
{
    public static WarehouseState ParseMapFromFile(string filename, int width, int height)
    {
        var input = File.ReadAllLines(filename);
        return ParseMapFromStringArray(input, width, height);
    }

    public static WarehouseState ParseMapFromStringArray(string[] input, int width, int height)
    {
        var state = new WarehouseState(width, height);
        for (int y = 0; y < height; y++)
        {
            var x = 0;
            foreach (var thing in input[y].AsSpan(0, width))
            { 
                state.AddThing(x++, y, thing);
            }
        }

        return state;
    }

    public static WarehouseTwoState ParseMapTwoFromFile(string filename, int width, int height)
    {
        var input = File.ReadAllLines(filename).Select(AdjustInput).ToArray();
        return ParseMapTwoFromStringArray(input, width * 2, height);
    }

    public static string AdjustInput(string input)
    {
        return new string(
            input.AsSpan().ToArray()
                .SelectMany<char, char>(c =>
                {
                    if (c == '@')
                    {
                        return ['@', '.'];
                    }

                    if (c == 'O')
                    {
                        return ['[', ']'];
                    }

                    return [c, c];
                })
                .ToArray());
    }

    public static WarehouseTwoState ParseMapTwoFromStringArray(string[] input, int width, int height)
    {
        var state = new WarehouseTwoState(width, height);
        for (int y = 0; y < height; y++)
        {
            var x = 0;
            foreach (var thing in input[y].AsSpan(0, width))
            {
                state.AddThing(x++, y, thing);
            }
        }

        return state;
    }

    public static IEnumerable<char> ParseMoves(string[] inputs)
    {
        return inputs
            .SelectMany(line => line.AsSpan().ToArray());
    }

    public static (int vecX, int vecY) VecFromMoveChar(char c)
    {
        if (c == '^') { return (0, -1); }
        if (c == 'v') { return (0, 1); }
        if (c == '>') { return (1, 0); }
        if (c == '<') { return (-1, 0); }

        Console.WriteLine($"Unknown Move: {c}");
        return (0, 0);
    }

    public static (bool vertical, int vec) VecForMapTwoFromMoveChar(char c)
    {
        if (c == '^') { return (true, -1); }
        if (c == 'v') { return (true, 1); }
        if (c == '>') { return (false, 1); }
        if (c == '<') { return (false, -1); }

        Console.WriteLine($"Unknown Move: {c}");
        return (false, 0);
    }

    public static void PartOne()
    {
        var state = ParseMapFromFile(@"Day15\input-map.txt", 50, 50);
        var vecs = ParseMoves(File.ReadAllLines(@"Day15\input-moves.txt")).Select(VecFromMoveChar);
        foreach (var vec in vecs)
        {
            state.AttemptMove(vec.vecX, vec.vecY);
        }

        var gpsSum = state.FindAllBoxesGpsValue().Sum();

        Console.WriteLine($"Sum: {gpsSum}");
    }

    public static void PartTwo()
    {
        var state = ParseMapTwoFromFile(@"Day15\input-map.txt", 50, 50);
        var vecs = ParseMoves(File.ReadAllLines(@"Day15\input-moves.txt")).Select(VecForMapTwoFromMoveChar);
        foreach (var vec in vecs)
        {
            if (vec.vertical)
            {
                state.AttemptVerticalMove(vec.vec);
            }
            else
            {
                state.AttemptHorizontalMove(vec.vec);
            }
        }

        var gpsSum = state.FindAllBoxesGpsValue().Sum();

        Console.WriteLine($"Sum: {gpsSum}");
    }
}

internal class WarehouseTwoState
{
    private readonly int _width;
    private readonly int _height;
    private readonly char[,] _warehouse;
    private int _robotX;
    private int _robotY;


    public WarehouseTwoState(int width, int height)
    {
        _width = width;
        _height = height;
        _warehouse = new char[width, height];
        _robotX = -1;
        _robotY = -1;

        // Initially empty warehouse
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            _warehouse[x, y] = '.';
        }
    }

    public void AddThing(int x, int y, char thing)
    {
        if (thing == '#' || thing == '[' || thing == ']')
        {
            _warehouse[x, y] = thing;
        }

        if (thing == '@')
        {
            _robotX = x;
            _robotY = y;
        }
    }

    public void AttemptHorizontalMove(int vecX)
    {
        // are there boxes ahead of us?
        var boxCount = 0;
        var firstNonBoxX = _robotX + vecX;
        while (_warehouse[firstNonBoxX, _robotY] == '[' || _warehouse[firstNonBoxX, _robotY] == ']')
        {
            boxCount += 1;
            firstNonBoxX += vecX;
        }

        // Is there a space avaiable?
        if (_warehouse[firstNonBoxX, _robotY] == '.')
        {
            // Move any boxes in the way
            if (boxCount > 0)
            {
                for (int x = firstNonBoxX; x != _robotX + vecX; x -= vecX)
                {
                    _warehouse[x, _robotY] = _warehouse[x - vecX, _robotY];
                }
                _warehouse[_robotX + vecX, _robotY] = '.';
            }

            // Move the robot
            _robotX += vecX;
        }
    }

    public void AttemptVerticalMove(int vecY)
    {
        if (PushXs(_robotY + vecY, vecY, new[] { _robotX }, out var pushedXs))
        {
            // Clear the pushed row
            foreach (var pushedX in pushedXs)
            {
                _warehouse[pushedX, _robotY + vecY] = '.';
            }
            // Move
            _robotY += vecY;
        }
        //}
    }

    private bool PushXs(int pushY, int vecY, int[] xsPushing, [NotNullWhen(returnValue: true)]out int[]? xsPushed)
    {
        if (xsPushing.Length == 0)
        {
            xsPushed = new int[0];
            return true;
        }

        List<int> xsAffected = new List<int>();
        foreach (var x in xsPushing)
        {
            if (_warehouse[x, pushY] == '#')
            {
                // pushing against a wall, can't do it!
                xsPushed = null;
                return false;
            }

            if (_warehouse[x, pushY] == '[')
            {
                if (!xsAffected.Contains(x))
                {
                    xsAffected.Add(x);
                    xsAffected.Add(x+1);
                }
            }
            if (_warehouse[x, pushY] == ']')
            {
                if (!xsAffected.Contains(x))
                {
                    xsAffected.Add(x);
                    xsAffected.Add(x - 1);
                }
            }
        }

        if (PushXs(pushY + vecY, vecY, xsAffected.ToArray(), out var xsIPushed))
        {
            // We could push, so copy our pushing items up
            for (int x = 0; x < _width; x++)
            {
                if (xsAffected.Contains(x))
                {
                    _warehouse[x, pushY + vecY] = _warehouse[x, pushY];
                }
                else if (xsIPushed.Contains(x))
                {
                    _warehouse[x, pushY + vecY] = '.';
                }
            }
            
            xsPushed = xsAffected.ToArray();
            return true;
        }

        xsPushed = null;
        return false;
    }

    public IEnumerable<int> FindAllBoxesGpsValue()
    {
        for (int y = 0; y < _height; y++)
        for (int x = 0; x < _width; x++)
        {
            if (_warehouse[x, y] == '[')
            {
                yield return 100 * y + x;
            }
        }
    }


    public string[] RenderState()
    {
        var state = new string[_height];
        for (int y = 0; y < _height; y++)
        {
            state[y] = string.Join("",
                Enumerable.Range(0, _width)
                    .Select(x =>
                    {
                        if (_robotX == x && _robotY == y)
                        {
                            return '@';
                        }

                        return _warehouse[x, y];
                    })
            );
        }

        return state;
    }
}

internal class WarehouseState
{
    private readonly int _width;
    private readonly int _height;
    private readonly char[,] _warehouse;
    private int _robotX;
    private int _robotY;


    public WarehouseState(int width, int height)
    {
        _width = width;
        _height = height;
        _warehouse = new char[width, height];
        _robotX = -1;
        _robotY = -1;

        // Initially empty warehouse
        for (int y = 0; y<height;y++)
        for (int x = 0; x < width; x++)
        {
            _warehouse[x, y] = '.';
        }
    }

    public void AddThing(int x, int y, char thing)
    {
        if (thing == '#' || thing == 'O')
        {
            _warehouse[x, y] = thing;
        }

        if (thing == '@')
        {
            _robotX = x;
            _robotY = y;
        }
    }

    public void AttemptMove(int vecX, int vecY)
    {
        // are there boxes ahead of us?
        var boxCount = 0;
        var firstNonBoxX = _robotX + vecX;
        var firstNonBoxY = _robotY + vecY;
        while (_warehouse[firstNonBoxX, firstNonBoxY] == 'O')
        {
            boxCount += 1;
            firstNonBoxX += vecX;
            firstNonBoxY += vecY;
        }

        // Is there a space avaiable?
        if (_warehouse[firstNonBoxX, firstNonBoxY] == '.')
        {
            // Move any boxes in the way
            if (boxCount > 0)
            {
                _warehouse[_robotX + vecX, _robotY + vecY] = '.';
                _warehouse[firstNonBoxX, firstNonBoxY] = 'O';
            }

            // Move the robot
            _robotX += vecX;
            _robotY += vecY;
        }
    }

    public IEnumerable<int> FindAllBoxesGpsValue()
    {
        for (int y =0; y < _height; y++)
        for (int x = 0; x < _width; x++)
        {
            if (_warehouse[x, y] == 'O')
            {
                yield return 100 * y + x;
            }
        }
    }

    public string[] RenderState()
    {
        var state = new string[_height];
        for (int y = 0; y < _height; y++)
        {
            state[y] = string.Join("",
                Enumerable.Range(0, _width)
                    .Select(x =>
                    {
                        if (_robotX == x && _robotY == y)
                        {
                            return '@';
                        }

                        return _warehouse[x, y];
                    })
            );
        }

        return state;
    }

}