using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Structures;
using NUnit.Framework;

namespace ConsoleApp1.Year2024.Day16;

internal class ReindeerMaze
{
    public static void PartOne()
    {
        var (maze, startX, startY, endX, endY) = ParseMaze();

        var startNode = maze.IndexFromCoord(startX, startY);
        var endNode1 = maze.IndexFromCoord(endX, endY);
        var endNode2 = endNode1 + maze.CellCount;

        var minimumCostToHorizontalNode = MinimumCost(maze, out var distances1, startNode, endNode1);
        var minimumCostToVerticalNode = MinimumCost(maze, out var distances2, startNode, endNode2);
        var minimumCost = Math.Min(minimumCostToHorizontalNode, minimumCostToVerticalNode);

        Console.WriteLine($"Minimum cost: {minimumCost}");
    }

    public static void PartTwo()
    {
        var (maze, startX, startY, endX, endY) = ParseMaze();

        var startNode = maze.IndexFromCoord(startX, startY);
        var endNode1 = maze.IndexFromCoord(endX, endY);
        var endNode2 = endNode1 + maze.CellCount;

        var costOfBestRouteToHorizontalNode = MinimumCost(maze, out var distances1, startNode, endNode1);
        var costOfBestRouteToVerticalNode = MinimumCost(maze, out var distances2, startNode, endNode2);
        var bestRouteCost = Math.Min(costOfBestRouteToHorizontalNode, costOfBestRouteToVerticalNode);

        _ = MinimumCost(maze, out var reverseDistances1, endNode1, startNode);
        _ = MinimumCost(maze, out var reverseDistances2, endNode2, startNode);

        var cellsCountOnBestRoutes = Enumerable.Range(0, maze.CellCount * 2)
            .Where(node => distances1[node] + reverseDistances1[node] == bestRouteCost
            || distances2[node] + reverseDistances2[node] == bestRouteCost)
            .Select(node => node < maze.CellCount ? node : node - maze.CellCount)
            .Distinct()
            .Count();

        Console.WriteLine($"Cells on best routes: {cellsCountOnBestRoutes}");

        //List<int> cellsOnBestRoutes = new List<int>();
        //maze.ForEachCell((x, y, c) =>
        //{

        //    var cellIndex = maze.IndexFromCoord(x, y);
        //    var horizontalNode = cellIndex;
        //    var verticalNode = cellIndex + maze.CellCount;

        //    if (distances1[horizontalNode] < int.MaxValue
        //        && CostViaNode(maze, startNode, horizontalNode, endNode1) == bestRouteCost)
        //    {
        //        cellsOnBestRoutes.Add(cellIndex);
        //        return;
        //    }
        //    if (distances1[verticalNode] < int.MaxValue
        //        && CostViaNode(maze, startNode, verticalNode, endNode1) == bestRouteCost)
        //    {
        //        cellsOnBestRoutes.Add(cellIndex);
        //        return;
        //    }
        //    if (distances2[horizontalNode] < int.MaxValue
        //        && CostViaNode(maze, startNode, horizontalNode, endNode2) == bestRouteCost)
        //    {
        //        cellsOnBestRoutes.Add(cellIndex);
        //        return;
        //    }
        //    if (distances2[verticalNode] < int.MaxValue
        //        && CostViaNode(maze, startNode, verticalNode, endNode2) == bestRouteCost)
        //    {
        //        cellsOnBestRoutes.Add(cellIndex);
        //        return;
        //    }
        //});

        //Console.WriteLine($"Cells on best routes: {cellsOnBestRoutes.Count}");
    }

    private static int CostViaNode(Grid maze, int startNode, int viaNode, int endNode)
    {
        return MinimumCost(maze, out _, startNode, viaNode)
               + MinimumCost(maze, out _, viaNode, endNode);

    }

    private static (Grid maze, int startX, int startY, int endX, int endY) ParseMaze()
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
        return (maze, startX, startY, endX, endY);
    }

    public static int MinimumCost(Grid maze, out int[] distances, int startNode, int endNode1)
    {
        var shortestPathFound = new bool[maze.CellCount * 2];
        var distance = new int[maze.CellCount * 2];

        // Initialise distances to "infinite"
        for (int node = 0; node < distance.Length; node++)
        {
            distance[node] = int.MaxValue;
        }

        // Set the start node (horizontal) to distance 0
        distance[startNode] = 0;


        // Djikstra's algorithm
        while (!shortestPathFound[endNode1])
        {
            // Find the node with the shortest distance that has not had its shortest path found but has been reached by another considered node
            var node = Enumerable.Range(0, maze.CellCount * 2)
                .Where(n => !shortestPathFound[n] && distance[n] < int.MaxValue)
                .OrderBy(n => distance[n])
                .FirstOrDefault();

            // The structure of the inputs means node 0 is always a wall so should not be reachable
            // therefore a 0 here means we found no connected nodes left to consider
            if (node == 0)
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

        distances = distance;
        return distance[endNode1];
    }

}
