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
        dial.TurnRight(8);
        Assert.That(dial.DialNumber, Is.EqualTo(19));
    }

    [Test]
    public void Example2_TurnLeftAfterTurningRight()
    {
        var dial = new Dial(11);
        dial.TurnRight(8);
        dial.TurnLeft(19);
        Assert.That(dial.DialNumber, Is.EqualTo(0));
    }

    [Test]
    public void DialWrapsAroundFromZero()
    {
        var dial = new Dial(0);
        dial.TurnLeft(1);
        Assert.That(dial.DialNumber, Is.EqualTo(99));
    }

    [Test]
    public void DialWrapsAroundFromNinetyNine()
    {
        var dial = new Dial(99);
        dial.TurnRight(1);
        Assert.That(dial.DialNumber, Is.EqualTo(0));
    }
}