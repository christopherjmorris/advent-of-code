using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ConsoleApp1.Structures;

namespace ConsoleApp1.Year2024.Day14;

internal class RestroomRedoubt
{
    public const int AreaWidth = 101;
    public const int AreaHeight = 103;
    public const int HalfWidth = 50;
    public const int HalfHeight = 51;
    public static IEnumerable<Robot> Parse(string[] inputs)
    {
        var regex = new Regex(@"p=(-?\d+),(-?\d+) v=(-?\d+),(-?\d+)");
        foreach (var input in inputs)
        {
            var match = regex.Match(input);
            if (match.Success)
            {
                yield return new Robot(
                    int.Parse(match.Groups[1].Value),
                    int.Parse(match.Groups[2].Value),
                    int.Parse(match.Groups[3].Value),
                    int.Parse(match.Groups[4].Value)
                );
            }
        }
    }

    

    public static (int xPos, int yPos) GetPosition(Robot robbie, int seconds, int width, int height)
    {
        var newX = (robbie.XPos + seconds * robbie.XVel) % width;
        var newY = (robbie.YPos + seconds * robbie.YVel) % height;
        if (newX < 0) { newX += width; }
        if (newY < 0) { newY += height; }

        return (
            newX,
            newY
            );
    }

    public static int GetQuadrant(int x, int y, int halfWidth, int halfHeight)
    {
        if (x == halfWidth) { return -1; }
        if (y == halfHeight) { return -1; }

        return (x < halfWidth ? 0 : 1) + 2 * (y < halfHeight ? 0 : 1);
    }

    public static void PartOne()
    {
        var robbies = Parse(File.ReadAllLines(@"Day14\input.txt"));
        Console.WriteLine($"Robbies: {robbies.Count()}");

        var quadrants = robbies
            .Select(r => GetPosition(r, 100, AreaWidth, AreaHeight))
            .GroupBy(position => GetQuadrant(position.xPos, position.yPos, HalfWidth, HalfHeight));

        foreach (var quadrant in quadrants)
        {
            Console.WriteLine($"Quadrant: {quadrant.Key}: {quadrant.Count()}");
        }

        var safetyFactor = quadrants
            .Where(q => 0 <= q.Key)
            .Select(g => g.Count())
            .Aggregate(1, (accumulate, quadrantCount) => accumulate * quadrantCount);
        Console.WriteLine($"Safety factor: {safetyFactor}");
    }

    public static void PartTwo()
    {
        var robbies = 
            Parse(File.ReadAllLines(@"Day14\input.txt"))
                .Select(state => new MovableRobot(state, AreaWidth, AreaHeight))
                .ToArray();

        bool keepStepping = true;
        var stepCount = 0;

        RenderRobots(robbies, AreaWidth, AreaHeight, stepCount);

        while (keepStepping)
        {
            stepCount++;
            foreach (var robbie in robbies)
            {
                robbie.Step();
            }

            RenderRobotsToFile(robbies, AreaWidth, AreaHeight, stepCount);

            Console.WriteLine();
            //var input = Console.ReadLine();
            //if (input.Length > 0)
            //{
            //    keepStepping = false;
            //}
        }

    }

    public static void RenderRobots(IEnumerable<MovableRobot> robbies, int width, int height, int stepCount)
    {
        Console.WriteLine($"Step {stepCount}");
        Console.WriteLine();

        var groups = robbies.GroupBy(r => r.PositionIndex).ToDictionary(g => g.Key, g => g.Count());
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var pos = y * width + x;
                if (groups.TryGetValue(pos, out var count))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(count < 10 ? count : "*");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write('.');
                }
            }
            Console.WriteLine();
        }
        Console.ResetColor();
    }

    public static void RenderRobotsToFile(IEnumerable<MovableRobot> robbies, int width, int height, int stepCount)
    {
        var filename = $"day14-step{stepCount:D5}.bmp";
        if (File.Exists(filename))
        {
            return;
        }
        using (var image = new Bitmap(width, height))
        {
            var groups = robbies.GroupBy(r => r.PositionIndex).ToDictionary(g => g.Key, g => g.Count());

            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var pos = y * width + x;
                if (groups.TryGetValue(pos, out var count))
                {
                    image.SetPixel(x, y, Color.Lime);
                }
                else
                {
                    image.SetPixel(x, y, Color.Black);
                }
            }

            image.Save(filename, ImageFormat.Bmp);
        }
    }
}

internal record Robot(int XPos, int YPos, int XVel, int YVel);

internal class MovableRobot
{
    private readonly Robot _initialState;
    private readonly int _width;
    private readonly int _height;
    private int _x;
    private int _y;

    public MovableRobot(Robot initialState, int areaWidth, int areaHeight)
    {
        _initialState = initialState;
        _width = areaWidth;
        _height = areaHeight;

        _x = initialState.XPos;
        _y = initialState.YPos;

    }

    public int PositionIndex => _y * _width + _x;

    public void Step()
    {
        var newX = (_x + _initialState.XVel) % _width;
        var newY = (_y + _initialState.YVel) % _height;
        if (newX < 0) { newX += _width; }
        if (newY < 0) { newY += _height; }

        _x = newX;
        _y = newY;

    }
}