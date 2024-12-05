using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day05;

internal class PrintQueue
{
    public static (PrintRule[] rules, Update[] updates) Parse()
    {
        bool readingUpdates = false;
        var rules = new List<PrintRule>();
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
                    rules.Add(new PrintRule(int.Parse(ruleParts[0]), int.Parse(ruleParts[1])));
                }
            }
            else
            {
                // Read an update
                var updateParts = line.Split(',');
                updates.Add(new Update(updateParts.Select(int.Parse).ToArray()));
            }
        }

        return (rules.ToArray(), updates.ToArray());
    }

    public static int SumOfMiddlePages(PrintRule[] rules, Update[] updates)
    {
        int runningTotal = 0;
        foreach (var update in updates)
        {
            if (rules.All(rule => rule.SatisfiedBy(update)))
            {
                runningTotal += update.MiddlePage;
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

internal class Update
{
    private readonly Dictionary<int, int> _pageIndex = new();
    private readonly int _middlePage;

    public Update(int[] pages)
    {
        for (int i = 0; i < pages.Length; i++)
        {
            _pageIndex.Add(pages[i], i);
        }

        _middlePage = pages[pages.Length / 2];
    }

    public int MiddlePage => _middlePage;

    public bool TryGetPage(int page, out int index)
    {
        return _pageIndex.TryGetValue(page, out index);
    }

    
}
