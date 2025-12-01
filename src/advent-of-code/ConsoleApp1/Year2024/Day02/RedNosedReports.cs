using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day02
{
    internal class RedNosedReports
    {
        public static async Task<int> CountSafeReports()
        {
            int safeReports = 0;

            var reports = File.ReadLines(@"Day02\day02input1.txt")
                .Select(ParseReport);
            foreach (var report in reports)
            {
                if (IsSafeWithDampener(report))
                {
                    safeReports++;
                }
            }

            return safeReports;
        }

        public static int[] ParseReport(string line)
        {
            return line.Split(' ')
                .Select(int.Parse)
                .ToArray();
        }

        public static bool IsSafe(int[] report)
        {
            bool direction = false;
            for (int i = 0; i < report.Length - 1; i++)
            {
                var diff = report[i + 1] - report[i];
                var absDiff = Math.Abs(diff);
                if (absDiff == 0 || 3 < absDiff)
                {
                    return false;
                }

                if (i == 0)
                {
                    direction = diff > 0;
                }
                else
                {
                    if (direction != diff > 0)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static bool IsSafeWithDampener(int[] report)
        {
            if (IsSafe(report))
            {
                return true;
            }

            foreach (var modifiedReport in RemoveLevel(report))
            {
                if (IsSafe(modifiedReport))
                {
                    return true;
                }
            }

            return false;
        }

        public static IEnumerable<int[]> RemoveLevel(int[] originalReport)
        {
            for (int i = 0; i < originalReport.Length; i++)
            {
                yield return originalReport.Take(i)
                        .Concat(originalReport.Skip(i + 1))
                        .ToArray();
            }
        }
    }
}
