using ConsoleApp1.Day02;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day01
{
    [TestFixture]
    internal class HistorianHysteriaTests
    {
        [TestCase("18102   93258", ExpectedResult = 18102)]
        [TestCase("34171   50404", ExpectedResult = 34171)]
        [TestCase("48236   60718", ExpectedResult = 48236)]
        [TestCase("10441   41669", ExpectedResult = 10441)]
        [TestCase("63428   45329", ExpectedResult = 63428)]
        [TestCase("42451   56834", ExpectedResult = 42451)]
        [TestCase("74881   39407", ExpectedResult = 74881)]
        [TestCase("32801   36101", ExpectedResult = 32801)]
        [TestCase("52771   79895", ExpectedResult = 52771)]
        [TestCase("41513   78731", ExpectedResult = 41513)]
        [TestCase("81076   52363", ExpectedResult = 81076)]
        [TestCase("87623   35520", ExpectedResult = 87623)]
        [TestCase("15259   96330", ExpectedResult = 15259)]
        public int GetFirstListNumber(string inputLine)
        {
            return HistorianHysteria.GetFirstListNumber(inputLine);
        }

        [TestCase("18102   93258", ExpectedResult = 93258)]
        [TestCase("34171   50404", ExpectedResult = 50404)]
        [TestCase("48236   60718", ExpectedResult = 60718)]
        [TestCase("10441   41669", ExpectedResult = 41669)]
        [TestCase("63428   45329", ExpectedResult = 45329)]
        [TestCase("42451   56834", ExpectedResult = 56834)]
        [TestCase("74881   39407", ExpectedResult = 39407)]
        [TestCase("32801   36101", ExpectedResult = 36101)]
        [TestCase("52771   79895", ExpectedResult = 79895)]
        [TestCase("41513   78731", ExpectedResult = 78731)]
        [TestCase("81076   52363", ExpectedResult = 52363)]
        [TestCase("87623   35520", ExpectedResult = 35520)]
        [TestCase("15259   96330", ExpectedResult = 96330)]
        public int GetSecondListNumber(string inputLine)
        {
            return HistorianHysteria.GetSecondListNumber(inputLine);
        }
    }
}
