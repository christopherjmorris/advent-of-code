using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Year2024.Day09
{
    internal class DiskDefragmenter
    {
        public static long GetChecksumPartOne()
        {
            var input = File.ReadAllLines(@"Day09\input.txt")[0];
            var diskmap = Parse(input);
            var compacted = GetCompactedFileIds(diskmap);

            //foreach (var fileId in defragged.Take(20))
            //{
            //    Console.WriteLine(fileId);
            //}
            //Console.WriteLine("...");
            var checksum = CalculateChecksum(compacted);

            return checksum;
        }

        public static long GetChecksumPartTwo()
        {
            var input = File.ReadAllLines(@"Day09\input.txt")[0];
            var diskmap = Parse(input);
            var defragged = GetDefraggedFileIds(diskmap);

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

        public static IEnumerable<int> GetCompactedFileIds(int[] diskmap)
        {
            var startBlockPointer = 0;
            var startWithinBlockPointer = 0;

            var endBlockPointer = diskmap.Length - 1;
            // Always want to look at even numbered blocks
            if (endBlockPointer % 2 == 1)
            { endBlockPointer -= 1; }
            var endWithinBlockPointer = diskmap[endBlockPointer] - 1;

            while (startBlockPointer < endBlockPointer
                   || startBlockPointer == endBlockPointer && startWithinBlockPointer <= endWithinBlockPointer)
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

        public static IEnumerable<int> GetDefraggedFileIds(int[] diskmap)
        {
            HashSet<int> movedFiles = new();
            var startBlockPointer = 0;

            var endBlockPointer = diskmap.Length - 1;
            // Always want to look at even numbered blocks
            if (endBlockPointer % 2 == 1)
            { endBlockPointer -= 1; }

            while (startBlockPointer <= endBlockPointer)
            {
                if (startBlockPointer % 2 == 0)
                {
                    // We are in a file block at the start pointer:
                    // Have we previously moved this file? If so it is empty space, otherwise it is the file
                    // return the entire file or space as appropriate
                    // then advance the pointer appropriately

                    var fileIdOrEmptyFile = movedFiles.Contains(startBlockPointer) ? -1 : startBlockPointer / 2;
                    foreach (var fileId in Enumerable.Repeat(fileIdOrEmptyFile, diskmap[startBlockPointer]))
                    { yield return fileId; }

                    startBlockPointer += 1;
                }
                else
                {
                    // we are within an empty block,

                    // We need to find the first file from the end up to our start pointer that
                    // a) hasn't already been moved and
                    // b) fits in the remaining space of this empty block
                    // We will need to return that file and mark it as moved,
                    // then update the remaining space and then continue searching FROM THIS POINT

                    // I think this will match what would happen in the materialized reality,
                    // because it doesn't create the space of the moved file, which is good because they would only be further considered by
                    // files later in the file which would actually find their space before that file had been moved

                    // I don't think we need to move our endpointer, as that will be handled by whether the file has been moved or not :/

                    var fileSearchPointer = endBlockPointer;
                    var spaceRemainingInFreeBlock = diskmap[startBlockPointer];
                    while (fileSearchPointer > startBlockPointer && spaceRemainingInFreeBlock > 0)
                    {
                        if (!movedFiles.Contains(fileSearchPointer))
                        {
                            if (diskmap[fileSearchPointer] <= spaceRemainingInFreeBlock)
                            {
                                foreach (var fileId in Enumerable.Repeat(fileSearchPointer / 2, diskmap[fileSearchPointer]))
                                { yield return fileId; }

                                spaceRemainingInFreeBlock -= diskmap[fileSearchPointer];

                                movedFiles.Add(fileSearchPointer);
                            }
                        }

                        fileSearchPointer -= 2;
                    }

                    // Nothing fits in the remaining space so it will be empty
                    foreach (var empty in Enumerable.Repeat(-1, spaceRemainingInFreeBlock))
                    { yield return empty; }

                    startBlockPointer += 1;
                }
            }
        }

        public static long CalculateChecksum(IEnumerable<int> fileIds)
        {
            return fileIds
                .Select((fileId, position) =>
                {
                    //Console.WriteLine($"{position} * {fileId} = {position * fileId}");
                    return fileId < 0 ? 0L : fileId * (long)position;
                })
                .Sum();
        }

    }


}
