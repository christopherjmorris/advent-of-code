using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using NUnit.Framework.Internal;
using NUnit.Framework.Legacy;

namespace ConsoleApp1.Year2024.Day02
{
    [TestFixture]
    public class RedNosedReportsTests
    {
        [TestCase("1", new[] { 1 })]
        [TestCase("1 2", new[] { 1, 2 })]
        public void ParseReport_Cases(string reportLine, int[] expectedReport)
        {
            var report = RedNosedReports.ParseReport(reportLine);

            CollectionAssert.AreEqual(expectedReport, report);
            
        }

        [TestCase(1, 1, ExpectedResult = false, TestName = "(single diff) Not increasing or decreasing")] // Not increasing or decreasing
        [TestCase(1, 2, ExpectedResult = true, TestName = "(single diff) Increasing within allowed range (1)")]
        [TestCase(1, 3, ExpectedResult = true, TestName = "(single diff) Increasing within allowed range (2)")]
        [TestCase(1, 4, ExpectedResult = true, TestName = "(single diff) Increasing within allowed range (3)")]
        [TestCase(1, 5, ExpectedResult = false, TestName = "(single diff) Increasing outside allowed range")]
        [TestCase(2, 1, ExpectedResult = true, TestName = "(single diff) Decreasing within allowed range")]
        [TestCase(1,2,2, ExpectedResult = false, TestName = "Second diff is equal to zero")]

        public bool IsSafe_WhenTwoNumbersAreSame_ReturnsFalse(params int[] report)
        {
            return RedNosedReports.IsSafe(report);

        }
    }
}
