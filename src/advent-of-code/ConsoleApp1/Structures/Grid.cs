namespace ConsoleApp1.Structures;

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

    public int IndexFromCoord(int x, int y)
    {
        return y * _width + x;
    }

    public void ForEachCell(Action<int, int, ReadOnlySpan<char>> action)
    {
        for (int y = 0; y < _height; y++)
            for (int x = 0; x < _width; x++)
            {
                action(x, y, GetAt(x, y));
            }
    }

    public IEnumerable<T> SelectManyFromAdjacentsTo<T>(int x, int y, Func<int, int, ReadOnlySpan<char>, IEnumerable<T>> func)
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

    public ReadOnlySpan<char> GetAt(int x, int y)
    {
        return _input[y].AsSpan(x, 1);
    }
}