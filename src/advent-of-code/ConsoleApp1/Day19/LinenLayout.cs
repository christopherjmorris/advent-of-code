using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day19;

internal class LinenLayout
{
    public static void PartOne()
    {
        var towels = File.ReadAllLines(@"Day19\input-towels.txt")[0].Split(',', StringSplitOptions.TrimEntries);
        var patterns = File.ReadAllLines(@"Day19\input-patterns.txt");

        var makeablePatterns = patterns
            .Where(pattern => CanMakePattern(pattern, towels))
            .Count();
        
        Console.WriteLine();
        Console.WriteLine($"Possible designs: {makeablePatterns}");
    }


    public static bool CanMakePattern(string pattern, string[] towels)
    {
        //if (pattern == "")
        //{
        //    return true;
        //}

        //foreach (var towel in towels)
        //{
        //    if (pattern.StartsWith(towel))
        //    {
        //        if (CanMakePattern(pattern.Substring(towel.Length), towels))
        //        {
        //            return true;
        //        }
        //    }
        //}
        //return false;

        Console.Write(".");
        return CanMakePattern(pattern.AsSpan(), towels);
    }

    public static bool CanMakePattern(ReadOnlySpan<char> pattern, string[] towels)
    {
        if (pattern.Length == 0)
        {
            return true;
        }

        foreach (var towel in towels)
        {
            if (pattern.StartsWith(towel.AsSpan()))
            {
                if (CanMakePattern(pattern.Slice(towel.Length), towels))
                {
                    return true;
                }
            }
        }

        return false;
    }

    
}