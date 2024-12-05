

using System.Formats.Asn1;

(var rules, var updates) = ConsoleApp1.Day05.PrintQueue.Parse();
Console.WriteLine(ConsoleApp1.Day05.PrintQueue.SumMiddleOfCorrectedPages(rules, updates));