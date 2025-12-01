using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day05;

internal class PrintQueue
{
    public static (RuleSet rules, Update[] updates) Parse()
    {
        bool readingUpdates = false;
        var rules = new RuleSet();
        var updates = new List<Update>();


        foreach (var line in File.ReadLines(@"Day05\input.txt"))
        {
            if (!readingUpdates)
            {
                // Read a print rule or look for the empty line
                if (string.IsNullOrEmpty(line))
                {
                    readingUpdates = true;
                }
                else
                {
                    var ruleParts = line.Split('|');
                    rules.AddRule(int.Parse(ruleParts[0]), int.Parse(ruleParts[1]));
                }
            }
            else
            {
                // Read an update
                var updateParts = line.Split(',');
                updates.Add(new Update(updateParts.Select(int.Parse).ToArray()));
            }
        }

        return (rules, updates.ToArray());
    }

    public static int SumOfMiddlePages(RuleSet rules, Update[] updates)
    {
        int runningTotal = 0;
        foreach (var update in updates)
        {
            if (rules.IsAcceptable(update))
            {
                runningTotal += update.MiddlePage;
            }
        }

        return runningTotal;
    }

    public static int SumMiddleOfCorrectedPages(RuleSet rules, Update[] updates)
    {
        int runningTotal = 0;
        foreach (var update in updates)
        {
            if (!rules.IsAcceptable(update))
            {
                // incorrectly ordered page.
                
                // Too Slow
                //var correctOrder = update.GetAllPermutations().FirstOrDefault(u => rules.IsAcceptable(u));
                //if (correctOrder == null)
                //{ Console.WriteLine("DID NOT FIND A CORRECT ORDER FOR PAGE");}
                //else
                //{
                //    runningTotal += correctOrder.MiddlePage;
                //}

                var acceptableOrders = update.GenerateAcceptableOrders(rules).ToArray();
                if (acceptableOrders.Length == 0)
                {
                    Console.WriteLine("No acceptable ordering for update!");
                    continue;
                }

                if (acceptableOrders.Length > 1)
                {
                    Console.WriteLine("Multiple acceptable ordering for update!");
                    continue;
                }

                

                runningTotal += acceptableOrders[0].MiddlePage;
            }
        }

        return runningTotal;
    }
}

internal class PrintRule
{
    private int _left;
    private int _right;

    public PrintRule(int left, int right)
    {
        _left = left;
        _right = right;
    }

    public bool SatisfiedBy(Update update)
    {
        if (update.TryGetPage(_left, out var pageIndexLeft) && update.TryGetPage(_right, out var pageIndexRight))
        {
            return pageIndexLeft < pageIndexRight;
        }

        return true;
    }
}

internal class RuleSet
{
    private readonly List<PrintRule> _allRules = new();
    private readonly Dictionary<int, List<int>> _keyedByRight = new();

    public void AddRule(int left, int right)
    {
        var printRule = new PrintRule(left, right);
        _allRules.Add(printRule);
        if (!_keyedByRight.TryGetValue(right, out var lefts))
        {
            lefts = new List<int>();
            _keyedByRight.Add(right, lefts);
        }
        lefts.Add(left);
    }

    public bool IsAcceptable(Update update)
    {
        return _allRules.All(rule => rule.SatisfiedBy(update));
    }

    public bool CheckIfCandidateCanBeToTheLeft(int candidateLeft, IEnumerable<int> others)
    {
        //Debug.WriteLine($"Checking if {candidateLeft} can be to the left of {string.Join(", ", others)}");
        if (_keyedByRight.TryGetValue(candidateLeft, out var lefts))
        {
            var existsAValueThanNeedsToBeToTheLeftOfTheCandidate = others.Any(lefts.Contains);
            //Debug.WriteLine($"Is there a blocking number? {existsAValueThanNeedsToBeToTheLeftOfTheCandidate} - blobking values: {string.Join(", ", lefts)}");

            return !existsAValueThanNeedsToBeToTheLeftOfTheCandidate;
        }

        return true;
    }

    public int RuleCount => _allRules.Count;
}

internal class Update
{
    private readonly int[] _pages;
    private readonly Dictionary<int, int> _pageIndex = new();
    private readonly int _middlePage;

    public Update(int[] pages)
    {
        _pages = pages;
        for (int i = 0; i < pages.Length; i++)
        {
            _pageIndex.Add(pages[i], i);
        }

        _middlePage = pages[pages.Length / 2];
    }

    public int MiddlePage => _middlePage;
    public IEnumerable<int> Pages => _pages;

    public bool TryGetPage(int page, out int index)
    {
        return _pageIndex.TryGetValue(page, out index);
    }

    public IEnumerable<Update> GenerateAcceptableOrders(RuleSet rules)
    {
        foreach (var acceptableOrder in AcceptableOrders(_pages, rules))
        {
            yield return new Update(acceptableOrder.ToArray());
        }
    }

    public IEnumerable<IEnumerable<int>> AcceptableOrders(IEnumerable<int> input, RuleSet rules)
    {
        if (input.Count() == 1)
        {
            return Enumerable.Repeat(input, 1);
        }

        return input.SelectMany((candidateLeft, index) =>
        {
            var others = input.Take(index).Concat(input.Skip(index + 1));
            //Debug.WriteLine($"Checking {candidateLeft} from {String.Join(", ", input)} against {String.Join(", ", others)}");
            if (rules.CheckIfCandidateCanBeToTheLeft(candidateLeft, others))
            {
                return AcceptableOrders(others, rules)
                    .Select(othersOrdered => Enumerable.Repeat(candidateLeft, 1).Concat(othersOrdered));
            }

            return Enumerable.Empty<IEnumerable<int>>();
        });
    }
    public IEnumerable<Update> GetAllPermutations()
    {
        foreach (var candidateOrder in Permutate(_pages, _pages.Length))
        {
            yield return new Update(candidateOrder.ToArray());
        }
    }

    private IEnumerable<IEnumerable<int>> Permutate(IEnumerable<int> input, int count)
    {
        if (count == 0)
        {
            yield return Enumerable.Empty<int>();
            yield break;
        }

        foreach (var perm in input.SelectMany((v, i) =>
        
            Permutate(input.Take(i).Concat(input.Skip(i + 1)), count - 1)
                .Select(others => Enumerable.Repeat(v, 1).Concat(others))
        ))
        {
            yield return perm;
        }
        //for (int i = 0; i < input.Length; i++)
        //{
        //    var others = input.Take(i).Concat(input.Skip(i + 1)).ToArray();
        //    foreach (var perms in Permutate(others))
        //    {
        //        yield return Enumerable.Repeat(input[i], 1).Concat(perms).ToArray();
        //    }
        //}
    }
}
