using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2025.Day01;

internal class DialTests
{
    private readonly (Dial.Direction, int)[] _longExampleSequenceOfTurns =
    [
        (Dial.Direction.Left, 68),
        (Dial.Direction.Left, 30),
        (Dial.Direction.Right, 48),
        (Dial.Direction.Left, 05),
        (Dial.Direction.Right, 60),
        (Dial.Direction.Left, 55),
        (Dial.Direction.Left, 1),
        (Dial.Direction.Left, 99),
        (Dial.Direction.Right, 14),
        (Dial.Direction.Left, 82)
    ];

    [Test]
    public void Example1_TurningDialToRight()
    {
        var dial = new Dial(11);
        dial.Turn(Dial.Direction.Right, 8);
        Assert.That(dial.DialNumber, Is.EqualTo(19));
    }

    [Test]
    public void Example2_TurnLeftAfterTurningRight()
    {
        var dial = new Dial(11);
        dial.Turn(Dial.Direction.Right, 8);
        dial.Turn(Dial.Direction.Left, 19);
        Assert.That(dial.DialNumber, Is.EqualTo(0));
    }

    [Test]
    public void DialWrapsAroundFromZero()
    {
        var dial = new Dial(0);
        dial.Turn(Dial.Direction.Left, 1);
        Assert.That(dial.DialNumber, Is.EqualTo(99));
    }

    [Test]
    public void DialWrapsAroundFromNinetyNine()
    {
        var dial = new Dial(99);
        dial.Turn(Dial.Direction.Right, 1);
        Assert.That(dial.DialNumber, Is.EqualTo(0));
    }

    [Test]
    public void DialCountsNumberOfTimesItHasPointedToZeroAfterATurn()
    {
        var dial = new Dial(50);

        var turns = _longExampleSequenceOfTurns;

        foreach (var (direction, clicks) in turns)
        {
            dial.Turn(direction, clicks);
        }

        Assert.That(dial.TimesPointedAtZeroAfterRotation, Is.EqualTo(3));
    }

    [Test]
    public void DialCountsNumberOfTimesItHasPointedToZeroDuringARotationRight()
    {
        var dial = new Dial(50);
        dial.Turn(Dial.Direction.Right, 1000);

        Assert.That(dial.TimesPointedAtZeroDuringOrAfterRotation, Is.EqualTo(10));
    }
    
    [Test]
    public void DialCountsNumberOfTimesItHasPointedToZeroDuringARotationLeft()
    {
        var dial = new Dial(50);
        dial.Turn(Dial.Direction.Left, 1000);

        Assert.That(dial.TimesPointedAtZeroDuringOrAfterRotation, Is.EqualTo(10));
    }

    [Test]
    public void DialCountsNumberOfTimesItHasPointedToZeroDuringATurn()
    {
        var dial = new Dial(50);

        var turns = _longExampleSequenceOfTurns;

        foreach (var (direction, clicks) in turns)
        {
            dial.Turn(direction, clicks);
        }

        Assert.That(dial.TimesPointedAtZeroDuringOrAfterRotation, Is.EqualTo(6));
    }

    [Test]
    public void DialCountsDuringOrAfter_TurnLeftAndEndsOnZero()
    {
        var dial = new Dial(50);
        dial.Turn(Dial.Direction.Left, 50);

        Assert.That(dial.TimesPointedAtZeroDuringOrAfterRotation, Is.EqualTo(1));
    }

    [Test]
    public void DialCountsDuringOrAfter_TurnLeftAndStartsOnZero()
    {
        var dial = new Dial(0);
        dial.Turn(Dial.Direction.Left, 50);

        Assert.That(dial.TimesPointedAtZeroDuringOrAfterRotation, Is.EqualTo(0));
    }

    [Test]
    public void DialCountsDuringOrAfter_TurnRightAndEndOnZero()
    {
        var dial = new Dial(50);
        dial.Turn(Dial.Direction.Right, 50);

        Assert.That(dial.TimesPointedAtZeroDuringOrAfterRotation, Is.EqualTo(1));
    }

    [Test]
    public void DialCountsDuringOrAfter_FirstTurnIsRightAndStartedOnZero()
    {
        var dial = new Dial(0);
        dial.Turn(Dial.Direction.Left, 50);

        Assert.That(dial.TimesPointedAtZeroDuringOrAfterRotation, Is.EqualTo(0));
    }
}