using ConsoleApp1.Day17;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ConsoleApp1.Day23;

internal class LanParty
{
    public static Dictionary<string, List<string>> GetConnections(IEnumerable<string> inputs)
    {
        var connections = new Dictionary<string, List<string>>();

        foreach (var input in inputs)
        {
            var computers = input.Split('-');

            if (!connections.TryGetValue(computers[0], out var connections0))
            {
                connections0 = new List<string>();
                connections.Add(computers[0], connections0);
            }
            if (!connections.TryGetValue(computers[1], out var connections1))
            {
                connections1 = new List<string>();
                connections.Add(computers[1], connections1);
            }

            connections0.Add(computers[1]);
            connections1.Add(computers[0]);
        }

        return connections;
    }

    public static int CountGroupsOfThreeWhereContainTComputer(Dictionary<string, List<string>> connections)
    {
        var countofGroupsOfThree = 0;
        HashSet<string> computersConsidered = new();

        foreach (var computer in connections.Keys.Where(computer => computer.StartsWith('t')))
        {
            computersConsidered.Add(computer);
            var connectionsToConsider = connections[computer].Where(connected => !computersConsidered.Contains(connected)).ToArray();

            for (int a = 0; a < connectionsToConsider.Length; a++)
            for (int b = a + 1; b < connectionsToConsider.Length; b++)
            {
                if (connections.TryGetValue(connectionsToConsider[a], out var connectionsFromA)
                    && connectionsFromA.Contains(connectionsToConsider[b]))
                {
                    countofGroupsOfThree += 1;
                }
            }
        }

        return countofGroupsOfThree;
    }

    public static void PartOne()
    {
        var connections = GetConnections(File.ReadAllLines(@"Day23\input.txt"));
        var count = CountGroupsOfThreeWhereContainTComputer(connections);

        Console.WriteLine($"Groups: {count}");
    }

    public static void PartTwo()
    {
        var connections = GetConnections(File.ReadAllLines(@"Day23\input.txt"));
        var computers = connections.Keys.ToArray();

        string[] largestGroupSoFar = Array.Empty<string>();

        for (int rootComputerIndex = 0; rootComputerIndex < computers.Length; rootComputerIndex++)
        {
            // How many computers can be in this group?
            var computersRemaining = computers.Length - rootComputerIndex;
            if (computersRemaining < largestGroupSoFar.Length)
            {
                break;
            }

            if (TryFindLargerGroup(computers, connections, [computers[rootComputerIndex]], rootComputerIndex + 1,
                    largestGroupSoFar.Length, out var largestGroupWithThisRoot))
            {
                largestGroupSoFar = largestGroupWithThisRoot;
            }
        }

        var password = string.Join(',', largestGroupSoFar.Order());
        Console.WriteLine($"Password: { password }");

    }

    private static bool TryFindLargerGroup(string[] computers, Dictionary<string, List<string>> connections, string[] computersAlreadyInGroup, int fromIndex, int largestSizeSoFar, out string[] group)
    {
        if (computers.Length <= fromIndex)
        {
            // We have reached the end of the list of computers!
            group = computersAlreadyInGroup;
            return largestSizeSoFar < computersAlreadyInGroup.Length;
        }

        group = Array.Empty<string>();

        // With the remaining computers, is it possible to make a larger group?
        var computersRemaining = computers.Length - fromIndex;
        var maxPossibleGroupSize = computersAlreadyInGroup.Length + computersRemaining;
        if (maxPossibleGroupSize < largestSizeSoFar)
        {
            group = Array.Empty<string>();
            return false;
        }

        var foundALargerGroup = false;

        if (connections.TryGetValue(computers[fromIndex],
                out var connectionsFromThisComputer) // Does the computer have any connections?
            && computersAlreadyInGroup.All(c =>
                connectionsFromThisComputer
                    .Contains(c))) // And is it connected to all the computers already in this group?
        {
            // Try the largest group including this computer
            var groupSoFarIncludingThisComputer =
                computersAlreadyInGroup.Concat(Enumerable.Repeat(computers[fromIndex], 1)).ToArray();

            foundALargerGroup = TryFindLargerGroup(computers, connections, groupSoFarIncludingThisComputer, fromIndex + 1,
                largestSizeSoFar, out group);
        }

        var largestSizeSoFar2 = foundALargerGroup ? group.Length : largestSizeSoFar;

        // Try a find a larger group not including this computer
        if (TryFindLargerGroup(computers, connections, computersAlreadyInGroup, fromIndex + 1, largestSizeSoFar2, out var groupNotIncludingThis))
        {
            group = groupNotIncludingThis;
            return true;
        }
        // Otherwise, what did we have from the first check?
        // (group is already set to the group if it found one)
        return foundALargerGroup;
    }
}