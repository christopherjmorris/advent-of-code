using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day19;

internal class LinenLayoutTests
{
    [TestCase("brwrr", true)]
    [TestCase("bggr", true)]
    [TestCase("gbbr", true)]
    [TestCase("rrbgbr", true)]
    [TestCase("ubwu", false)]
    [TestCase("bwurrg", true)]
    [TestCase("brgr", true)]
    [TestCase("bbrgwb", false)]
    public void CanMakePattern_Examples(string pattern, bool expectedAnswer)
    {
        var towels = new string[] { "r", "wr", "b", "g", "bwu", "rb", "gb", "br" };

        Assert.That(LinenLayout.CanMakePattern(pattern, towels), Is.EqualTo(expectedAnswer));
    }
}