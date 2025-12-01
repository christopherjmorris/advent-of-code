using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day03
{
    [TestFixture]
    internal class MullItOverTests
    {
        [Test]
        public void FindMuls_WorksOnExampleInput()
        {
            var input = @"xmul(2,4)%&mul[3,7]!@^do_not_mul(5,5)+mul(32,64]then(mul(11,8)mul(8,5))";

            var results = MullItOver.FindMuls(input).ToArray();

            Assert.That(results, Has.Length.EqualTo(4));
            Assert.That(results[0], Is.EqualTo((2, 4)));
            Assert.That(results[1], Is.EqualTo((5, 5)));
            Assert.That(results[2], Is.EqualTo((11, 8)));
            Assert.That(results[3], Is.EqualTo((8, 5)));
        }

        [Test]
        public void FindSources_WorksOnExampleInput()
        {
            var input = @"xmul(2,4)&mul[3,7]!^don't()_mul(5,5)+mul(32,64](mul(11,8)undo()?mul(8,5))";

            var results = MullItOver.FindInstructionSource(input).ToArray();

            Assert.That(results, Has.Length.EqualTo(6));

        }

        [Test]
        public void RunProgramWithConditional_WorksOnExampleInput()
        {
            var input = @"xmul(2,4)&mul[3,7]!^don't()_mul(5,5)+mul(32,64](mul(11,8)undo()?mul(8,5))";

            var result = MullItOver.ExecuteProgramWithConditionals(input);

            Assert.That(result, Is.EqualTo(48));

        }

    }
}
