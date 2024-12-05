using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Day05;

[TestFixture]
internal class PrintQueueTests
{
    public static readonly PrintRule[] Example1Rules = new[]
    {
        new PrintRule(47, 53),
        new PrintRule(97, 13),
        new PrintRule(97, 61),
        new PrintRule(97, 47),
        new PrintRule(75, 29),
        new PrintRule(61, 13),
        new PrintRule(75, 53),
        new PrintRule(29, 13),
        new PrintRule(97, 29),
        new PrintRule(53, 29),
        new PrintRule(61, 53),
        new PrintRule(97, 53),
        new PrintRule(61, 29),
        new PrintRule(47, 13),
        new PrintRule(75, 47),
        new PrintRule(97, 75),
        new PrintRule(47, 61),
        new PrintRule(75, 61),
        new PrintRule(47, 29),
        new PrintRule(75, 13),
        new PrintRule(53, 13),
    };

    public static readonly Update[] Example1Updates = new[]
    {
        new Update(new[] { 75, 47, 61, 5 }),
        new Update(new[] { 97, 61, 53, 29, 13 }),
        new Update(new[] { 75, 29, 13 }),
        new Update(new[] { 75, 97, 47, 61, 53 }),
        new Update(new[] { 61, 13, 29, }),
        new Update(new[] { 97, 13, 75, 29, 47 })
    };

    [Test]
    public void Example()
    {
        var sum = PrintQueue.SumOfMiddlePages(Example1Rules, Example1Updates);
        Assert.That(sum, Is.EqualTo(143));
    }

    [Test]
    public void ParsingRules()
    {
        (var rules, _) = PrintQueue.Parse();
        Assert.That(rules.Length, Is.EqualTo(1176));
    }

    [Test]
    public void Updates()
    {
        (_, var updates) = PrintQueue.Parse();
        Assert.That(updates.Length, Is.EqualTo(200));
    }
}