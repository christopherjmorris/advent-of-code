//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using ConsoleApp1.Structures;
//using NUnit.Framework;

//namespace ConsoleApp1.Day10;

//internal class HoofItTests
//{
//    private static string[] ExampleOne = new[]
//    {
//        "...0...",
//        "...1...",
//        "...2...",
//        "6543456",
//        "7.....7",
//        "8.....8",
//        "9.....9",
//    };

//    [Test]
//    public void TestExampleOne()
//    {
//        var map = Grid.ParseFromStringArray(ExampleOne);

//        Assert.That(HoofIt.FindTotalScoreAndRating(map).score, Is.EqualTo(2));
//    }

//    private static string[] PartTwoExampleOne = new[]
//    {
//        ".....0.",
//        "..4321.",
//        "..5..2.",
//        "..6543.",
//        "..7..4.",
//        "..8765.",
//        "..9....",
//    };

//    [Test]
//    public void TestPartTwoExampleOne_Rating()
//    {
//        var map = Grid.ParseFromStringArray(PartTwoExampleOne);

//        Assert.That(HoofIt.FindTotalScoreAndRating(map).rating, Is.EqualTo(3));
//    }
//}