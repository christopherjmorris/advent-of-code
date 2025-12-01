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
    }
}
