using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day05;

[TestFixture]
internal class PrintQueueTests
{
    public static readonly RuleSet Example1Rules = new RuleSet();

    public static void PopulateRules()
    {
        Example1Rules.AddRule(47, 53);
        Example1Rules.AddRule(97, 13);
        Example1Rules.AddRule(97, 61);
        Example1Rules.AddRule(97, 47);
        Example1Rules.AddRule(75, 29);
        Example1Rules.AddRule(61, 13);
        Example1Rules.AddRule(75, 53);
        Example1Rules.AddRule(29, 13);
        Example1Rules.AddRule(97, 29);
        Example1Rules.AddRule(53, 29);
        Example1Rules.AddRule(61, 53);
        Example1Rules.AddRule(97, 53);
        Example1Rules.AddRule(61, 29);
        Example1Rules.AddRule(47, 13);
        Example1Rules.AddRule(75, 47);
        Example1Rules.AddRule(97, 75);
        Example1Rules.AddRule(47, 61);
        Example1Rules.AddRule(75, 61);
        Example1Rules.AddRule(47, 29);
        Example1Rules.AddRule(75, 13);
        Example1Rules.AddRule(53, 13);
    }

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
        PopulateRules();
        var sum = PrintQueue.SumOfMiddlePages(Example1Rules, Example1Updates);
        Assert.That(sum, Is.EqualTo(143));
    }

    [Test]
    public void ParsingRules()
    {
        (var rules, _) = PrintQueue.Parse();
        Assert.That(rules.RuleCount, Is.EqualTo(1176));
    }

    [Test]
    public void Updates()
    {
        (_, var updates) = PrintQueue.Parse();
        Assert.That(updates.Length, Is.EqualTo(200));
    }

    [Test]
    public void Ruleset_EmptyRuleSet_ALlowsAnyCanbdidateOnThELeft()
    {
        var ruleSet = new RuleSet();
        Assert.That(ruleSet.CheckIfCandidateCanBeToTheLeft(1, new[] { 2, 3, 4 }), Is.True);
    }

    [Test]
    public void RuleSet_RuleSetThatDisallowsCandidate_ReturnsFalse()
    {
        var ruleset = new RuleSet();
        ruleset.AddRule(2, 1);
        Assert.That(ruleset.CheckIfCandidateCanBeToTheLeft(1, new[] { 2 }), Is.False);
    }

    [Test]
    public void RuleSet_RuleSetThatAllowsCandidate_ReturnsTrue()
    {
        var ruleset = new RuleSet();
        ruleset.AddRule(1, 2);
        Assert.That(ruleset.CheckIfCandidateCanBeToTheLeft(1, new[] { 2 }), Is.True);
    }

    [Test]
    public void RuleSet_RuleSetThatIncludesAllowCandidateAndDisallowCandidate_ReturnsFalse()
    {
        var ruleset = new RuleSet();
        ruleset.AddRule(1, 2);
        ruleset.AddRule(2, 1);
        Assert.That(ruleset.CheckIfCandidateCanBeToTheLeft(1, new[] { 2 }), Is.False);
    }

    [Test]
    public void RuleSet_RuleSetThatIncludesAllowCandidateAgainstOneOtherAndDisallowCandidateAgainstOneOther_ReturnsFalse()
    {
        var ruleset = new RuleSet();
        ruleset.AddRule(1, 2);
        ruleset.AddRule(3, 1);
        Assert.That(ruleset.CheckIfCandidateCanBeToTheLeft(1, new[] { 2, 3 }), Is.False);
    }

    [Test]
    public void Update_GenerateAcceptableOrders_ThreePagesToBeReversed()
    {
        var ruleset = new RuleSet();
        ruleset.AddRule(2, 1);
        ruleset.AddRule(3, 2);
        var update = new Update(new[] { 1, 2, 3 });

        var acceptableUpdates = update.GenerateAcceptableOrders(ruleset).ToArray();
        Assert.That(acceptableUpdates.Length, Is.EqualTo(1));
        Assert.That(acceptableUpdates[0].Pages, Is.EquivalentTo(new int[] { 3, 2, 1 }));
    }


}