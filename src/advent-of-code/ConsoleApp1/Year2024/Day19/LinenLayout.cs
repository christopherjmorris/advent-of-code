using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day19;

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

    public static void PartTwo()
    {
        var towels = File.ReadAllLines(@"Day19\input-towels.txt")[0].Split(',', StringSplitOptions.TrimEntries);
        var patterns = File.ReadAllLines(@"Day19\input-patterns.txt");

        var makeablePatterns = patterns
            .Sum(pattern => CountWaysToMakePattern(pattern, towels));

        Console.WriteLine();
        Console.WriteLine($"Cout of all possible designs: {makeablePatterns}");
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

        //return CanMakePattern(pattern.AsSpan(), towels);

        // Attempt with looking from both ends
        //var patternCharArray = pattern.AsSpan().ToArray();
        //var reversedCharArray = patternCharArray.Reverse().ToArray();

        //var processedTowels = towels
        //    .Select(t => (t, new string(t.AsSpan().ToArray().Reverse().ToArray()), t.Length))
        //    .OrderByDescending(t => t.Length)
        //    .ToArray();

        //return CanMakePatternFromBothEnds(patternCharArray, reversedCharArray, 0, 0, processedTowels);

        // Attempt with tree lookup structure for towels
        var forwardTowels = new Tree<char>();
        var reverseTowels = new Tree<char>();

        foreach (var towel in towels)
        {
            var forwardChars = towel.ToCharArray();
            var reverseChars = forwardChars.Reverse().ToArray();

            forwardTowels.Add(forwardChars);
            reverseTowels.Add(reverseChars);
        }

        return CanMakePatternWithTrees(pattern.ToCharArray(), 0, pattern.Length, forwardTowels, reverseTowels);

    }

    private static long CountWaysToMakePattern(string pattern, string[] towels)
    {
        Console.Write(".");
        var forwardTowels = new Tree<char>();
        var reverseTowels = new Tree<char>();

        foreach (var towel in towels)
        {
            var forwardChars = towel.ToCharArray();
            var reverseChars = forwardChars.Reverse().ToArray();

            forwardTowels.Add(forwardChars);
            reverseTowels.Add(reverseChars);
        }

        var cacheOfCounts = new Dictionary<int, long>();
        return CountWaysToMakePattern(pattern.ToCharArray(), 0, pattern.Length, forwardTowels, cacheOfCounts);

    }

    private static long CountWaysToMakePattern(char[] pattern, int startIndex, int endIndex, Tree<char> forwardTowels,
        Dictionary<int, long> cache)
    {
        if (cache.TryGetValue(startIndex, out var count))
        {
            return count;
        }

        if (startIndex == endIndex)
        {
            // Huzzah we have matched the entire pattern
            cache.Add(startIndex, 1);
            return 1;
        }

        var matchingTowelLengthsFromStart =
            forwardTowels.FindDepthsMatching(GetCharsFromStart(pattern, startIndex, endIndex)).ToArray();

        if (matchingTowelLengthsFromStart.Length == 0)
        {
            // can't match this pattern
            cache.Add(startIndex, 0);
            return 0;
        }

        var result = matchingTowelLengthsFromStart
            .Select(towelLength =>
                CountWaysToMakePattern(pattern, startIndex + towelLength, endIndex, forwardTowels, cache))
            .Sum();

        cache.Add(startIndex, result);
        return result;
    }

    private static bool CanMakePatternWithTrees(char[] pattern, int startIndex, int endIndex, Tree<char> forwardTowels, Tree<char> reverseTowels)
    {
        if (startIndex == endIndex)
        {
            // Huzzah we have matched the entire pattern
            return true;
        }

        var matchingTowelLengthsFromStart = forwardTowels.FindDepthsMatching(GetCharsFromStart(pattern, startIndex, endIndex)).ToArray();
        var matchingTowelLengthsFromEnd = reverseTowels.FindDepthsMatching(GetCharsFromEnd(pattern, startIndex, endIndex)).ToArray();

        if (matchingTowelLengthsFromStart.Length == 0 || matchingTowelLengthsFromEnd.Length == 0)
        {
            // can't match this pattern
            return false;
        }

        // recurse against the smaller list
        if (matchingTowelLengthsFromStart.Length < matchingTowelLengthsFromEnd.Length)
        {
            foreach (var towelLength in matchingTowelLengthsFromStart)
            {
                if (CanMakePatternWithTrees(pattern, startIndex + towelLength, endIndex, forwardTowels, reverseTowels))
                {
                    return true;
                }
            }
        }
        else
        {
            foreach (var towelLength in matchingTowelLengthsFromEnd)
            {
                if (CanMakePatternWithTrees(pattern, startIndex, endIndex - towelLength, forwardTowels, reverseTowels))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static IEnumerable<char> GetCharsFromStart(char[] pattern, int startIndex, int endIndex)
    {
        for (var pointer = startIndex; pointer < endIndex; pointer++)
        {
            yield return pattern[pointer];
        }
    }
    private static IEnumerable<char> GetCharsFromEnd(char[] pattern, int startIndex, int endIndex)
    {
        for (var pointer = endIndex; startIndex < pointer; pointer--)
        {
            yield return pattern[pointer - 1];
        }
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

    public static bool CanMakePatternFromBothEnds(char[] pattern, char[] reversedPattern, int indexFromStart, int indexFromEnd, (string towel, string reversed, int length)[] towels)
    {
        var lengthRemaining = pattern.Length - indexFromStart - indexFromEnd;
        if (lengthRemaining == 0)
        {
            return true;
        }


        // Get the possible towels that could be at the start, and the possible towels that could be at the end
        var startTowelCandidates = towels
            .Where(towel => pattern.Skip(indexFromStart).Take(towel.length).SequenceEqual(towel.towel))
            ;
        var endTowelCandidates = towels
            .Where(towel => reversedPattern.Skip(indexFromEnd).Take(towel.length).SequenceEqual(towel.reversed))
            ;

        if (!startTowelCandidates.Any() || !endTowelCandidates.Any())
        {
            // Can't make this pattern
            return false;
        }

        // Try in order of size descending, from either end
        var joinedCandidates = startTowelCandidates.Select(towel => (towel, true))
            .Concat(endTowelCandidates.Select(towel => (towel, false)))
            .OrderByDescending(towelAndEnd => towelAndEnd.towel.length);

        foreach (var towelAndEnd in joinedCandidates)
        {
            if (towelAndEnd.Item2)
            {
                // candidate is from the start
                if (CanMakePatternFromBothEnds(pattern, reversedPattern, indexFromStart + towelAndEnd.towel.length,
                        indexFromEnd, towels))
                {
                    return true;
                }
            }
            else
            {
                // candidate is from the end of the string
                if (CanMakePatternFromBothEnds(pattern, reversedPattern, indexFromStart,
                        indexFromEnd + towelAndEnd.towel.length, towels))
                {
                    return true;
                }
            }
        }

        return false;

    }
}

public class Tree<T>
{
    private class Node<T>
    {
        private Dictionary<T, Node<T>> _childNodes = new();
        private bool _isItem;

        public bool IsItem => _isItem;

        public bool TryGetChild(T child, [NotNullWhen(returnValue: true)] out Node<T>? node)
        {
            return _childNodes.TryGetValue(child, out node);
        }

        public void Add(T[] item, int index)
        {
            if (index == item.Length)
            {
                _isItem = true;
            }
            else
            {

                if (!_childNodes.TryGetValue(item[index], out var childNode))
                {
                    childNode = new Node<T>();
                    _childNodes.Add(item[index], childNode);
                }
                childNode.Add(item, index + 1);
            }
        }
    }

    private readonly Node<T> _rootNode = new ();
    public void Add(T[] item)
    {
        _rootNode.Add(item, 0);
    }
    public IEnumerable<int> FindDepthsMatching(IEnumerable<T> inputSequence)
    {
        var depth = 0;
        var node = _rootNode;

        foreach (var t in inputSequence)
        {
            if (node.TryGetChild(t, out node))
            {
                depth += 1;
                if (node.IsItem)
                {
                    yield return depth;
                }
            }
            else
            {
                yield break;
            }
        }
    }
}