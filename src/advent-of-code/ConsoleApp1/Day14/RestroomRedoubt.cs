using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp1.Day14;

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

    public static (int xPos, int yPos) GetPositionAfter100(Robot robbie)
    {
        return (
            (robbie.XPos + 100 * robbie.XVel) % AreaWidth,
            (robbie.YPos + 100 * robbie.YVel) % AreaHeight
            );
    }

    public static IEnumerable<int> GetQuadrant(int x, int y)
    {
        if (x == HalfWidth) { yield break; }
        if (y == HalfHeight) { yield break; }

        yield return (x < HalfWidth ? 0 : 1) + 2 * (y < HalfHeight ? 0 : 1);
    }

    public static void PartOne()
    {
        var robbies = Parse(File.ReadAllLines(@"Day14\input.txt"));
        Console.WriteLine($"Robbies: {robbies.Count()}");

        var quadrants = robbies
            .Select(GetPositionAfter100)
            .SelectMany(position => GetQuadrant(position.xPos, position.yPos))
            .GroupBy(quadrant => quadrant);

        foreach (var quadrant in quadrants)
        {
            Console.WriteLine($"Quadrant: {quadrant.Key}: {quadrant.Count()}");
        }

        var safetyFactor = quadrants
            .Select(g => g.Count())
            .Aggregate(1, (accumulate, quadrantCount) => accumulate * quadrantCount);
        Console.WriteLine($"Safety factor: {safetyFactor}");
    }
}

internal record Robot(int XPos, int YPos, int XVel, int YVel);