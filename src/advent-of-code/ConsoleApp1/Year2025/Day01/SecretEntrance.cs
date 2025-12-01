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

        Console.WriteLine($"Number of Zeroes: {dial.TimesPointedAtZero}");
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

internal class Dial
{
    public enum Direction
    {
        Left,
        Right
    }

    private int _dialNumber;
    private int _timesPointedAtZero = 0;

    public Dial(int startingNumber)
    {
        _dialNumber = startingNumber;
    }

    public int DialNumber => _dialNumber;

    public int TimesPointedAtZero => _timesPointedAtZero;

    public void Turn(Direction direction, int clicks)
    {
        switch (direction)
        {
            case Direction.Left:
                TurnLeft(clicks);
                break;
            case Direction.Right:
                TurnRight(clicks);
                break;
        }
    }

    private void TurnRight(int clicks)
    {
        _dialNumber += clicks;
        while (99 < DialNumber)
        {
            _dialNumber -= 100;
        }

        CheckForZero();
    }

    private void TurnLeft(int clicks)
    {
        _dialNumber -= clicks;
        while (DialNumber < 0)
        {
            _dialNumber += 100;
        }
        CheckForZero();
    }

    private void CheckForZero()
    {
        if (_dialNumber == 0)
        {
            _timesPointedAtZero++;
        }
    }
}