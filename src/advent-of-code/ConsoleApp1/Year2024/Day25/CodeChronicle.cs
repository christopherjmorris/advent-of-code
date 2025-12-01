using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day25;

internal class CodeChronicle
{
    public static void ParseLocksAndKeys(string[] input, Action<int, int[]> onLock, Action<int, int[]> onKey)
    {
        for (int id = 0; id * 8 < input.Length; id++)
        {
            int line0 = id * 8;
            var isLock = false;
            char[][] pattern;
            if (input[line0] == "#####")
            {
                // lock
                isLock = true;
                pattern =
                [
                    input[line0 + 1].ToCharArray(),
                    input[line0 + 2].ToCharArray(),
                    input[line0 + 3].ToCharArray(),
                    input[line0 + 4].ToCharArray(),
                    input[line0 + 5].ToCharArray(),

                ];
            }
            else
            {
                // key
                pattern =
                [
                    input[line0 + 5].ToCharArray(),
                    input[line0 + 4].ToCharArray(),
                    input[line0 + 3].ToCharArray(),
                    input[line0 + 2].ToCharArray(),
                    input[line0 + 1].ToCharArray(),
                ];
            }

            var spec = new int[5];
            for (int column = 0; column < spec.Length; column++)
            {
                int height = 0;
                while (height < 5 && pattern[height][column] != '.')
                {
                    height++;
                }

                spec[column] = height;
            }

            if (isLock)
            {

                onLock(id, spec);
            }
            else
            {
                onKey(id, spec);
            }

            Console.Write(".");
        }
    }

    public static void PartOne()
    {
        var locks = new List<int[]>();
        var keys = new KeyStore();

        ParseLocksAndKeys(File.ReadAllLines(@"Day25\input.txt"),
            (_, l) => locks.Add(l),
            keys.Add);

        var lockAndKeyPairsCount = locks
            .Select(keys.GetKeysCountThatFitLock)
            .Sum();

        Console.WriteLine($"Pairs: {lockAndKeyPairsCount}");
    }

    public static void PartOneSimplerApproach()
    {
        var locks = new List<int[]>();
        var keys = new List<int[]>();

        ParseLocksAndKeys(File.ReadAllLines(@"Day25\input.txt"),
            (_, l) => locks.Add(l),
            (_, k) => keys.Add(k));

        var lockAndKeyPairsCount = locks
            .SelectMany(l => keys.Select(k => (l, k)))
            .Count(lk => Enumerable.Range(0, 5).All(column => lk.l[column] + lk.k[column] < 6));

        Console.WriteLine($"Pairs: {lockAndKeyPairsCount}");
    }
}

internal class KeyStore
{
    private Dictionary<int, List<int>>[] _keyIdsMatchingLockPinHeights =
    [
        new Dictionary<int, List<int>>(),
        new Dictionary<int, List<int>>(),
        new Dictionary<int, List<int>>(),
        new Dictionary<int, List<int>>(),
        new Dictionary<int, List<int>>(),
    ];

    public void Add(int keyId, int[] key)
    {
        for(int column = 0; column < _keyIdsMatchingLockPinHeights.Length; column++)
        {
            for (int lockPinHeight = 5 - key[column]; 0 <= lockPinHeight; lockPinHeight--)
            {
                if (!_keyIdsMatchingLockPinHeights[column].TryGetValue(lockPinHeight, out var keyList))
                {
                    keyList = new List<int>();
                    _keyIdsMatchingLockPinHeights[column].Add(lockPinHeight, keyList);
                }

                keyList.Add(keyId);
            }
        }
    }

    public int GetKeysCountThatFitLock(int[] lock0)
    {
        if (!_keyIdsMatchingLockPinHeights[0].TryGetValue(lock0[0], out var candidateKeys))
        {
            return 0;
        }

        for (int column = 1; column < _keyIdsMatchingLockPinHeights.Length; column++)
        {
            if (!_keyIdsMatchingLockPinHeights[0].TryGetValue(lock0[0], out var keysForColumn))
            {
                return 0;
            }

            candidateKeys = candidateKeys
                .Where(keysForColumn.Contains)
                .ToList();
        }

        return candidateKeys.Count;
    }
}