using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day14;

internal class RestroomRedoubtTests
{
    [TestCase(1, 4, 1)]
    [TestCase(2, 6, 5)]
    public void ExampleRobotAfterNSteps(int steps, int expectedX, int expectedY)
    {
        // p=2,4 v=2,-3
        var robbie = new Robot(2, 4, 2, -3);

        var (x, y) = RestroomRedoubt.GetPosition(robbie, steps, 11, 7);
        Assert.That(x, Is.EqualTo(expectedX));
        Assert.That(y, Is.EqualTo(expectedY));
    }
}