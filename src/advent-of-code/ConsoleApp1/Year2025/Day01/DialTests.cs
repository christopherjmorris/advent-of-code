using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2025.Day01;

internal class DialTests
{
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
        Assert.That(dial.TimesPointedAtZero, Is.EqualTo(0));

        dial.TurnLeft(68);  // 82
        Assert.That(dial.TimesPointedAtZero, Is.EqualTo(0));
        dial.TurnLeft(30);  // 52
        Assert.That(dial.TimesPointedAtZero, Is.EqualTo(0));
        dial.TurnRight(48); // 0  ****
        Assert.That(dial.TimesPointedAtZero, Is.EqualTo(1));
        dial.TurnLeft(05);  // 95
        Assert.That(dial.TimesPointedAtZero, Is.EqualTo(1));
        dial.TurnRight(60); // 55
        Assert.That(dial.TimesPointedAtZero, Is.EqualTo(1));
        dial.TurnLeft(55);  // 0  ****
        Assert.That(dial.TimesPointedAtZero, Is.EqualTo(2));
        dial.TurnLeft(1);   // 99
        Assert.That(dial.TimesPointedAtZero, Is.EqualTo(2));
        dial.TurnLeft(99);  // 0  ****
        Assert.That(dial.TimesPointedAtZero, Is.EqualTo(3));
        dial.TurnRight(14); // 14
        Assert.That(dial.TimesPointedAtZero, Is.EqualTo(3));
        dial.TurnLeft(82);  // 32
        Assert.That(dial.TimesPointedAtZero, Is.EqualTo(3));
    }

}