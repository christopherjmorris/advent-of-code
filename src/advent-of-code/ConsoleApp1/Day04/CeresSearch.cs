using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day04
{
    internal class CeresSearch
    {
        public static int FindInWordsearch()
        {
            var puzzle = ConvertToPuzzle(File.ReadAllLines(@"Day04\day04input.txt"));
            return FindXs(puzzle);
        }

        internal static char[][] ConvertToPuzzle(string[] puzzleInput)
        {
            var puzzle = puzzleInput
                .SelectMany<string,char[]>(line => line.Length > 0 ? new [] {line.ToCharArray()} : Array.Empty<char[]>())
                .ToArray();
            return puzzle;
        }

        public static int Find(char[][] puzzle)
        {
            var runningTotal = 0;

            var width = puzzle[0].Length;
            var height = puzzle.Length;

            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (puzzle[y][x] == 'X')
                {
                    if (SearchHorizontalRight(x, y, puzzle, width, height)) { runningTotal++; }
                    if (SearchHorizontalLeft(x, y, puzzle, width, height)) { runningTotal++; }
                    if (SearchVerticalDown(x, y, puzzle, width, height)) { runningTotal++; }
                    if (SearchVerticalUp(x, y, puzzle, width, height)) { runningTotal++; }
                    if (SearchDiagonalRightDown(x, y, puzzle, width, height)) { runningTotal++; }
                    if (SearchDiagonalRightUp(x, y, puzzle, width, height)) { runningTotal++; }
                    if (SearchDiagonalLeftDown(x, y, puzzle, width, height)) { runningTotal++; }
                    if (SearchDiagonalLeftUp(x, y, puzzle, width, height)) { runningTotal++; }
                }
            }

            return runningTotal;
        }

        public static int FindXs(char[][] puzzle)
        {
            var runningTotal = 0;

            var width = puzzle[0].Length;
            var height = puzzle.Length;

            for (int y = 1; y < height - 1; y++)
            for (int x = 1; x < width - 1; x++)
            {
                if (CheckForX(x, y, puzzle))
                {
                    runningTotal++;
                }
            }

            return runningTotal;
        }

        internal static bool CheckForX(int x, int y, char[][] puzzle)
        {
            // no need for range checks this time
            if (puzzle[y][x] != 'A')
            {
                return false;
            }

            // Diagonal \
            if ((puzzle[y - 1][x - 1] != 'M' || puzzle[y + 1][x + 1] != 'S')
                && (puzzle[y - 1][x - 1] != 'S' || puzzle[y + 1][x + 1] != 'M'))
            {
                return false;
            }

            // Diagonal /
            if ((puzzle[y - 1][x + 1] != 'M' || puzzle[y + 1][x - 1] != 'S')
                && (puzzle[y - 1][x + 1] != 'S' || puzzle[y + 1][x - 1] != 'M'))
            {
                return false;
            }

            return true;
        }

        internal static bool SearchHorizontalRight(int x, int y, char[][] puzzle, int width, int height)
        {
            return x + 3 < width
                   && puzzle[y][x + 1] == 'M'
                   && puzzle[y][x + 2] == 'A'
                   && puzzle[y][x + 3] == 'S';
        }

        internal static bool SearchHorizontalLeft(int x, int y, char[][] puzzle, int width, int height)
        {
            return 0 <= x - 3
                   && puzzle[y][x - 1] == 'M'
                   && puzzle[y][x - 2] == 'A'
                   && puzzle[y][x - 3] == 'S';
        }

        internal static bool SearchVerticalDown(int x, int y, char[][] puzzle, int width, int height)
        {
            return y + 3 < height
                   && puzzle[y + 1][x] == 'M'
                   && puzzle[y + 2][x] == 'A'
                   && puzzle[y + 3][x] == 'S';
        }

        internal static bool SearchVerticalUp(int x, int y, char[][] puzzle, int width, int height)
        {
            return 0 <= y - 3
                   && puzzle[y - 1][x] == 'M'
                   && puzzle[y - 2][x] == 'A'
                   && puzzle[y - 3][x] == 'S';
        }

        internal static bool SearchDiagonalRightDown(int x, int y, char[][] puzzle, int width, int height)
        {
            return x + 3 < width
                   && y + 3 < height
                   && puzzle[y + 1][x + 1] == 'M'
                   && puzzle[y + 2][x + 2] == 'A'
                   && puzzle[y + 3][x + 3] == 'S';
        }

        internal static bool SearchDiagonalRightUp(int x, int y, char[][] puzzle, int width, int height)
        {
            return x + 3 < width
                   && 0 <= y - 3
                   && puzzle[y - 1][x + 1] == 'M'
                   && puzzle[y - 2][x + 2] == 'A'
                   && puzzle[y - 3][x + 3] == 'S';
        }

        internal static bool SearchDiagonalLeftDown(int x, int y, char[][] puzzle, int width, int height)
        {
            return 0 <= x - 3
                   && y + 3 < height
                   && puzzle[y + 1][x - 1] == 'M'
                   && puzzle[y + 2][x - 2] == 'A'
                   && puzzle[y + 3][x - 3] == 'S';
        }

        internal static bool SearchDiagonalLeftUp(int x, int y, char[][] puzzle, int width, int height)
        {
            return 0 <= x - 3
                   && 0 <= y - 3
                   && puzzle[y - 1][x - 1] == 'M'
                   && puzzle[y - 2][x - 2] == 'A'
                   && puzzle[y - 3][x - 3] == 'S';
        }
    }

}
