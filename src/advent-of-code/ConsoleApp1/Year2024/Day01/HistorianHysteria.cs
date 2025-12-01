using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day01
{
    internal class HistorianHysteria
    {
        public static int CalculateTotalDistance()
        {
            var input = File.ReadAllLines(@"Day01\day01input1.txt");
            
            return input.Select(GetFirstListNumber).Order()
                .Zip(input.Select(GetSecondListNumber).Order())
                .Select(x => Math.Abs(x.Second - x.First))
                .Sum();
        }

        public static int CalculateSimilarity()
        {
            var input = File.ReadAllLines(@"Day01\day01input1.txt");

            return input.Select(GetFirstListNumber)
                .Select(firstNumber => firstNumber * input.Select(GetSecondListNumber).Count(second => firstNumber == second))
                .Sum();
        }

        public static int GetFirstListNumber(string inputLine)
        {
            return int.Parse(inputLine.Split(' ')[0]);
        }
        public static int GetSecondListNumber(string inputLine)
        {
            return int.Parse(inputLine.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]);
        }
    }
}
