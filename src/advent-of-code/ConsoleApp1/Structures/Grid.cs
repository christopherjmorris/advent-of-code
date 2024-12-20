using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace ConsoleApp1.Structures;

public class Grid<T>
{
    public static Grid<T> From<TSource>(Grid<TSource> template)
    {
        return new Grid<T>(template._width, template._height);
    }

    private readonly int _width;
    private readonly int _height;
    private readonly T[] _values;

    public Grid(int width, int height)
    {
        _width = width;
        _height = height;
        _values = new T[_width * _height];
    }

    public void Initialize(T initialValue)
    {
        for (var i = 0; i < _values.Length; i++)
        {
            _values[i] = initialValue;
        }
    }

    public void SetRow(int y, T[] xs)
    {
        Debug.Assert(xs.Length == _width);
        Debug.Assert(0 <= y && y < _height);

        xs.CopyTo(_values, y * _width);
    }

    public T this[int x, int y]
    {
        get => _values[IndexFromCoords(x, y)];
        set => _values[IndexFromCoords(x, y)] = value;
    }
    public T this[(int x, int y) cell]
    {
        get => _values[IndexFromCoords(cell.x, cell.y)];
        set => _values[IndexFromCoords(cell.x, cell.y)] = value;
    }

    private int IndexFromCoords(int x, int y)
    {
        return y * _width + x;
    }

    private (int x, int y) CoordsFromIndex(int i)
    {
        return (i % _width, i / _width);
    }

    public (int x, int y) FindFirst(Predicate<T> predicate)
    {
        var cell = _values.Index().FirstOrDefault(cell => predicate(cell.Item));
        return CoordsFromIndex(cell.Index);
    }

    public IEnumerable<(int x, int y)> GetAdjacents((int x, int y) cell)
    {
        return GetCellsAtManhattanDistanceFrom(cell, 1);
    }

    public IEnumerable<(int x, int y)> GetCellsAtManhattanDistanceFrom((int x, int y) cell, int distance)
    {
        Debug.Assert(distance >= 0);
        for (int xOffset = 0; xOffset <= distance; xOffset++)
        {
            var yOffset = distance - xOffset;

            if (0 <= cell.x - xOffset)
            {
                if (0 <= cell.y - yOffset) { yield return (cell.x - xOffset, cell.y - yOffset); }
                if (yOffset > 0 && cell.y + yOffset < _height) { yield return (cell.x - xOffset, cell.y + yOffset); }
            }

            if (xOffset > 0 && cell.x + xOffset < _width)
            {
                if (0 <= cell.y - yOffset) { yield return (cell.x + xOffset, cell.y - yOffset); }
                if (yOffset > 0 && cell.y + yOffset < _height) { yield return (cell.x + xOffset, cell.y + yOffset); }
            }
        }
    }

    public IEnumerable<(int x, int y)> EnumerateCells()
    {
        for(int y = 0; y < _height; y++)
        for (int x = 0; x < _width; x++)
        {
            yield return (x, y);
        }
    }
}


public class Grid
{
    private readonly string[] _input;
    private readonly int _width;
    private readonly int _height;

    public static Grid ParseFromFile(string path)
    {
        return ParseFromStringArray(File.ReadAllLines(path));
    }

    public static Grid ParseFromStringArray(string[] lines)
    {
        var width = lines[0].Length;
        var height = string.IsNullOrEmpty(lines[^1]) ? lines.Length - 1 : lines.Length; // don't include the possible empty line at the end
        return new Grid(lines, width, height);
    }

    private Grid(string[] input, int width, int height)
    {
        _input = input;
        _width = width;
        _height = height;
    }

    public int CellCount => _width * _height;

    public int Width => _width;

    public int Height => _height;

    public int IndexFromCoord(int x, int y)
    {
        return y * _width + x;
    }

    public (int x, int y) CoordFromIndex(int index)
    {
        return (index % _width, index / _width);
    }

    public void ForEachCell(Action<int, int, char> action)
    {
        for (int y = 0; y < _height; y++)
            for (int x = 0; x < _width; x++)
            {
                action(x, y, GetAt(x, y));
            }
    }

    public void ForEachAdjacent(int x, int y, Action<int, int, char> onCell, Action onOutsideGrid)
    {
        if (0 < x)
        {
            onCell(x - 1, y, GetAt(x - 1, y));
        }
        else
        {
            onOutsideGrid();
        }

        if (x + 1 < _width)
        {
            onCell(x + 1, y, GetAt(x + 1, y));
        }
        else
        {
            onOutsideGrid();
        }

        if (0 < y)
        {
            onCell(x, y - 1, GetAt(x, y - 1));
        }
        else
        {
            onOutsideGrid();
        }

        if (y + 1 < _height)
        {
            onCell(x, y + 1, GetAt(x, y + 1));
        }
        else
        {
            onOutsideGrid();
        }

    }

    public IEnumerable<T> SelectManyFromAdjacentsTo<T>(int x, int y, Func<int, int, char, IEnumerable<T>> func)
    {
        return GetAdjacents(x, y)
            .SelectMany(neighbour => func(neighbour.X, neighbour.Y, GetAt(neighbour.X, neighbour.Y)));
    }

    private IEnumerable<(int X, int Y)> GetAdjacents(int x, int y)
    {
        if (0 < x) { yield return (x - 1, y); }
        if (x + 1 < _width) { yield return (x + 1, y); }
        if (0 < y) { yield return (x, y - 1); }
        if (y + 1 < _height) { yield return (x, y + 1); }
    }

    public char GetAt(int x, int y)
    {
        return _input[y].AsSpan(x, 1)[0];
    }

    public bool ContainsCoord(int x, int y)
    {
        return 0 <= x && x < _width
                      && 0 <= y && y < _height;
    }
}