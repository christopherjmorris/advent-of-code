using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Day09;

internal class DiskDefragmenterTests
{
    public static readonly string Example1 = "2333133121414131402";
    public static readonly string Example2 = "12345";

    [Test]
    public void Parse()
    {
        Assert.That(DiskDefragmenter.Parse(Example2), Is.EquivalentTo(new int[] { 1, 2, 3, 4, 5}));
    }

    [Test]
    public void Defrag_Example2()
    {
        Assert.That(DiskDefragmenter.GetDefraggedFileIds(DiskDefragmenter.Parse(Example2)),
            Is.EquivalentTo(new int[] { 0, 2, 2, 1, 1, 1, 2, 2, 2 }));
    }

    [Test]
    public void Defrag_Example1()
    {
        Assert.That(DiskDefragmenter.GetDefraggedFileIds(DiskDefragmenter.Parse(Example1)),
            Is.EquivalentTo(new int[]
                { 0, 0, 9, 9, 8, 1, 1, 1, 8, 8, 8, 2, 7, 7, 7, 3, 3, 3, 6, 4, 4, 6, 5, 5, 5, 5, 6, 6 }));
    }

    [Test]
    public void Checksum_Example1()
    {
        var defragged = DiskDefragmenter.GetDefraggedFileIds(DiskDefragmenter.Parse(Example1));

        Assert.That(DiskDefragmenter.CalculateChecksum(defragged), Is.EqualTo(1928));
    }
}