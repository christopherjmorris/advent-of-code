using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day09;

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
        Assert.That(DiskDefragmenter.GetCompactedFileIds(DiskDefragmenter.Parse(Example2)),
            Is.EquivalentTo(new int[] { 0, 2, 2, 1, 1, 1, 2, 2, 2 }));
    }

    [Test]
    public void Defrag_Example1()
    {
        Assert.That(DiskDefragmenter.GetCompactedFileIds(DiskDefragmenter.Parse(Example1)),
            Is.EquivalentTo(new int[]
                { 0, 0, 9, 9, 8, 1, 1, 1, 8, 8, 8, 2, 7, 7, 7, 3, 3, 3, 6, 4, 4, 6, 5, 5, 5, 5, 6, 6 }));
    }

    [Test]
    public void Checksum_Example1()
    {
        var compacted = DiskDefragmenter.GetCompactedFileIds(DiskDefragmenter.Parse(Example1));

        Assert.That(DiskDefragmenter.CalculateChecksum(compacted), Is.EqualTo(1928));
    }

    [Test]
    public void Defrag_PartTwo_Example1()
    {
        var defraggedFileIds = DiskDefragmenter.GetDefraggedFileIds(DiskDefragmenter.Parse(Example1));

        var expectedFileIds = new int[]
        {
            0, 0, 9, 9, 2, 1, 1, 1, 7, 7, 7, -1, 4, 4, -1, 3, 3, 3, -1, -1, -1, -1, 5, 5, 5, 5, -1, 6, 6, 6, 6, -1, -1, -1, -1, -1, 8, 8, 8, 8
        };
        Assert.That(defraggedFileIds.Take(expectedFileIds.Length), Is.EquivalentTo(expectedFileIds));
        // Don't care that we output some extra empty fileids on the end
        Assert.That(defraggedFileIds.Skip(expectedFileIds.Length), Is.All.EqualTo(-1));
    }
    [Test]
    public void Checksum_PartTwo_Example1()
    {
        var defragged = DiskDefragmenter.GetDefraggedFileIds(DiskDefragmenter.Parse(Example1));
        Assert.That(DiskDefragmenter.CalculateChecksum(defragged), Is.EqualTo(2858));

    }
}