using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2025.Day01
{
    internal class ParseTests
    {
        [Test]
        public void LineStartsWith_L_ThenDirectionIsLeft()
        {
            var (direction, _) = SecretEntrance.ParseLine("L68");

            Assert.That(direction, Is.EqualTo(Dial.Direction.Left));
        }

        [Test]
        public void LineStartsWith_R_ThenDirectionIsRight()
        {
            var (direction, _) = SecretEntrance.ParseLine("R68");

            Assert.That(direction, Is.EqualTo(Dial.Direction.Right));
        }

        [TestCase("L68", 68)]
        [TestCase("L30", 30)]
        [TestCase("R48", 48)]
        [TestCase("L5", 5)]
        [TestCase("R60", 60)]
        [TestCase("L55", 55)]
        [TestCase("L1", 1)]
        [TestCase("L99", 99)]
        [TestCase("R14", 14)]
        [TestCase("L82", 82)]
        [TestCase("L234", 234)]
        public void RestOfLineIsInterpretedAsNumberOfClicks(string inputLine, int expectedClicks)
        {
            var (_, clicks) = SecretEntrance.ParseLine(inputLine);

            Assert.That(clicks, Is.EqualTo(expectedClicks));
        }
    }
}
