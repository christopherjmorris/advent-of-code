using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Structures;

namespace ConsoleApp1.Day15;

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
        var firstNonBoxY = _robotX + vecY;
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
            state[y] = String.Join("",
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