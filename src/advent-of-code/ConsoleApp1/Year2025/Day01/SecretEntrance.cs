using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2025.Day01;

internal class SecretEntrance
{
    public static void PartOne_CountZeroesPointedAt()
    {
        var input = File.ReadAllLines(@"Year2025\Day01\input.txt");

        var dial = new Dial(50);
        foreach (var (direction, clicks) in input.Select(ParseLine))
        {
            dial.Turn(direction, clicks);
        }

        Console.WriteLine($"Number of Zeroes after a rotation: {dial.TimesPointedAtZeroAfterRotation}");
        Console.WriteLine($"Number of Zeroes during or after a rotation: {dial.TimesPointedAtZeroDuringOrAfterRotation}");
    }

    public static (Dial.Direction direction, int clicks) ParseLine(string inputLine)
    {
        var direction = inputLine.StartsWith("R") ? Dial.Direction.Right : Dial.Direction.Left;
        if (!int.TryParse(inputLine.Substring(1), out var clicks))
        {
            throw new Exception();
        }
        return (direction, clicks);
    }
}