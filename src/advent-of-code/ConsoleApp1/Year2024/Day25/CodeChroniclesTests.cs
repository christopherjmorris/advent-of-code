using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day25;

internal class CodeChroniclesTests
{
    [Test]
    public void ParseKeys()
    {
        var input = new[]
        {
            ".....",
            "#....",
            "#....",
            "#...#",
            "#..##",
            "#.###",
            "#####",
            ""
        };

        var keys = new List<int[]>();
        CodeChronicle.ParseLocksAndKeys(input, (_,_)=> Assert.Fail("Should not have found a lock"), (_,k)=>keys.Add(k));
        Assert.That(keys, Has.Count.EqualTo(1));
        Assert.That(keys[0], Is.EqualTo(new[]{5, 0, 1, 2, 3}));
    }

    [Test]
    public void ParseLocks()
    {
        var input = new[]
        {
            "#####",
            "#.###",
            "#..##",
            "#...#",
            "#....",
            "#....",
            ".....",
            ""
        };

        var locks = new List<int[]>();
        CodeChronicle.ParseLocksAndKeys(input, (_, l) => locks.Add(l), (_,_) => Assert.Fail("Should not have found a key"));
        Assert.That(locks, Has.Count.EqualTo(1));
        Assert.That(locks[0], Is.EqualTo(new[] { 5, 0, 1, 2, 3 }));
    }
}