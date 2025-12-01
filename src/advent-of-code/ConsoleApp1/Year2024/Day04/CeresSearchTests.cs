using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day04
{
    [TestFixture]
    internal class CeresSearchTests
    {
        private readonly string[] exampleInput1 = new[]
        {
            "MMMSXXMASM",
            "MSAMXMSMSA",
            "AMXSXMAAMM",
            "MSAMASMSMX",
            "XMASAMXAMM",
            "XXAMMXXAMA",
            "SMSMSASXSS",
            "SAXAMASAAA",
            "MAMMMXMMMM",
            "MXMXAXMASX",
        };
        

        [TestCase(5, 0, true)]
        [TestCase(8,2,false)]
        public void TestHorizontalForwards(int x, int y, bool expectedResult)
        {
            var result = CeresSearch.SearchHorizontalRight(x, y, CeresSearch.ConvertToPuzzle(exampleInput1), 10, 10);

            Assert.That(result, Is.EqualTo(expectedResult));
        }

        [TestCase(6,4,true)]
        public void TestHorizontalBackwards(int x, int y, bool expectedResult)
        {
            var result = CeresSearch.SearchHorizontalLeft(x, y, CeresSearch.ConvertToPuzzle(exampleInput1), 10, 10);

            Assert.That(result, Is.EqualTo(expectedResult));
        }

        [Test]
        public void TestOVerallSearch()
        {
            var result = CeresSearch.Find(CeresSearch.ConvertToPuzzle(exampleInput1));

            Assert.That(result, Is.EqualTo(18));
        }

        private readonly string[] exampleInput2 = new[]
        {
            ".M.S......",
            "..A..MSMS.",
            ".M.S.MAA..",
            "..A.ASMSM.",
            ".M.S.M....",
            "..........",
            "S.S.S.S.S.",
            ".A.A.A.A..",
            "M.M.M.M.M.",
            ".........."
        };

        [Test]
        public void TextCheckForXs()
        {
            var result = CeresSearch.FindXs(CeresSearch.ConvertToPuzzle(exampleInput2));

            Assert.That(result, Is.EqualTo(9));
        }
    }
}
