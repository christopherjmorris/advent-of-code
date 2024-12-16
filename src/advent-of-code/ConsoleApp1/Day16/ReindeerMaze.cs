using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Structures;
using NUnit.Framework;

namespace ConsoleApp1.Day16;

internal class ReindeerMaze
{
    public static void PartOne()
    {
        var maze = Grid.ParseFromFile(@"Day16\input.txt");
        int startX = -1;
        int startY = -1;
        int endX = -1;
        int endY = -1;

        maze.ForEachCell((x, y, c) =>
        {
            if (c == 'S')
            {
                startX = x;
                startY = y;
            }

            if (c == 'E')
            {
                endX = x;
                endY = y;
            }
        });

        var minimumCost = MinimumCost(maze, startX, startY, endX, endY);

        Console.WriteLine($"Minimum cost: {minimumCost}");
    }

    public static int MinimumCost(Grid maze, int startX, int startY, int endX, int endY)
    {
        var shortestPathFound = new bool[maze.CellCount * 2];
        var distance = new int[maze.CellCount * 2];

        // Initialise distances to "infinite"
        for (int node = 0; node < distance.Length; node++)
        {
            distance[node] = int.MaxValue;
        }
        // Set the start node (horizontal) to distance 0
        distance[maze.IndexFromCoord(startX, startY)] = 0;

        var endNode1 = maze.IndexFromCoord(endX, endY);
        var endNode2 = endNode1 + maze.CellCount;

        // Djikstra's algorithm
        while (!shortestPathFound[endNode1] && !shortestPathFound[endNode2])
        {
            // Find the node with the shortest distance that has not had its shortest path found
            // This step looks like it might be inefficient with the current data structures - let's see
            var node = Enumerable.Range(0, maze.CellCount * 2)
                .Where(n => !shortestPathFound[n])
                .OrderBy(n => distance[n])
                .First();

            // Need to exit early if at least one of the exit nodes has found the shortest distance and it is less than this node
            // If you can't reach the exit node from both directions the exit on the while loop isn't enough to prevent problems
            if ((shortestPathFound[endNode1] && distance[endNode1] < distance[node])
                || (shortestPathFound[endNode2] && distance[endNode2] < distance[node]))
            {
                break;
            }

            // Mark node as shortest distance found
            shortestPathFound[node] = true;

            // Update all its neighbours
            if (node < maze.CellCount)
            {
                // We are on the horizontal node
                distance[node + maze.CellCount] = Math.Min(distance[node + maze.CellCount], distance[node] + 1000); // Turn 90 degrees onto vertical node
                var (x, y) = maze.CoordFromIndex(node);
                if (0 < x && maze.GetAt(x - 1, y) != '#')
                {
                    distance[maze.IndexFromCoord(x - 1, y)] = Math.Min(distance[maze.IndexFromCoord(x - 1, y)], distance[node] + 1);
                }
                if (x + 1 < maze.Width && maze.GetAt(x + 1, y) != '#')
                {
                    distance[maze.IndexFromCoord(x + 1, y)] = Math.Min(distance[maze.IndexFromCoord(x + 1, y)], distance[node] + 1);
                }
            }
            else
            {
                // We are on the vertical node
                distance[node - maze.CellCount] = Math.Min(distance[node - maze.CellCount], distance[node] + 1000); // Turn 90 degrees onto horizontal node
                var (x, y) = maze.CoordFromIndex(node - maze.CellCount);
                if (0 < y && maze.GetAt(x, y - 1) != '#')
                {
                    distance[maze.IndexFromCoord(x, y - 1) + maze.CellCount] = Math.Min(distance[maze.IndexFromCoord(x, y - 1) + maze.CellCount], distance[node] + 1);
                }
                if (y + 1 < maze.Height && maze.GetAt(x, y + 1) != '#')
                {
                    distance[maze.IndexFromCoord(x, y + 1) + maze.CellCount] = Math.Min(distance[maze.IndexFromCoord(x, y + 1) + maze.CellCount], distance[node] + 1);
                }
            }
        }

        return Math.Min(distance[endNode1], distance[endNode2]);
    }

}
