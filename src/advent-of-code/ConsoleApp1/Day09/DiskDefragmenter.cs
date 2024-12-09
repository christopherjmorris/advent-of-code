using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day09
{
    internal class DiskDefragmenter
    {
        public static long GetChecksumPartOne()
        {
            var input = File.ReadAllLines(@"Day09\input.txt")[0];
            var diskmap = Parse(input);
            var defragged = GetDefraggedFileIds(diskmap);

            //foreach (var fileId in defragged.Take(20))
            //{
            //    Console.WriteLine(fileId);
            //}
            //Console.WriteLine("...");
            var checksum = CalculateChecksum(defragged);

            return checksum;
        }

        public static int[] Parse(string input)
        {
            var map = new int[input.Length];

            for (int i = 0; i < input.Length; i++)
            {
                map[i] = int.Parse(input.AsSpan(i, 1));
            }

            return map;
        }

        public static IEnumerable<int> GetDefraggedFileIds(int[] diskmap)
        {
            var startBlockPointer = 0;
            var startWithinBlockPointer = 0;

            var endBlockPointer = diskmap.Length - 1;
            // Always want to look at even numbered blocks
            if (endBlockPointer % 2 == 1)
            { endBlockPointer -= 1; }
            var endWithinBlockPointer = diskmap[endBlockPointer] - 1;

            while (startBlockPointer < endBlockPointer
                   || (startBlockPointer == endBlockPointer && startWithinBlockPointer <= endWithinBlockPointer))
            {
                if (startBlockPointer % 2 == 0)
                {
                    // We are in a file block at the start pointer, return the file id
                    yield return startBlockPointer / 2;
                }
                else
                {
                    // we are within an empty block, return the file at the end pointer and move it backwards
                    // but skip the odd numbered blocks
                    yield return endBlockPointer / 2;

                    endWithinBlockPointer -= 1;
                    if (endWithinBlockPointer < 0)
                    {
                        endBlockPointer -= 2;
                        endWithinBlockPointer = diskmap[endBlockPointer] - 1;
                    }
                }

                // Advance the start pointer (over all blocks)
                startWithinBlockPointer += 1;
                if (startWithinBlockPointer >= diskmap[startBlockPointer])
                {
                    // advance to next block
                    do
                    {
                        startBlockPointer += 1;
                    } while (diskmap[startBlockPointer] == 0);
                    
                    startWithinBlockPointer = 0;
                }
            }
        }

        public static long CalculateChecksum(IEnumerable<int> fileIds)
        {
            return fileIds
                .Select((fileId, position) =>
                {
                    Console.WriteLine($"{position} * {fileId} = {position * fileId}");
                    return (long)fileId * (long)position;
                })
                .Sum();
        }

    }


}
