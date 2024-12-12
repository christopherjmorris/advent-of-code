using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Structures;

namespace ConsoleApp1.Day12;

internal class GardenGroups
{
    public static void PartOne()
    {
        var plots = Grid.ParseFromFile(@"Day12\input.txt");
        var cost = CalculateCost(plots);
        Console.WriteLine(cost);
    }


    public static int CalculateCost(Grid plots)
    {
        var runningCost = 0;
        var alreadyInRegions = new HashSet<int>();

        plots.ForEachCell((x, y, plant) =>
        {
            if (alreadyInRegions.Contains(plots.IndexFromCoord(x, y)))
            {
                return;
            }

            var (perimeter, area) = FindPlot(x, y, plant, plots, alreadyInRegions);
            runningCost += perimeter * area;
        });
        return runningCost;
    }

    public static (int perimeter, int area) FindPlot(int x, int y, char plant, Grid plots, HashSet<int> alreadyInRegions)
    {
        if (alreadyInRegions.Contains(plots.IndexFromCoord(x, y)))
        {
            return (0, 0);
        }

        alreadyInRegions.Add(plots.IndexFromCoord(x, y));

        var perimeter = 0;
        var area = 1;


        plots.ForEachAdjacent(x, y,
            (neighbourX, neighbourY, neighbourPlant) =>
            {
                if (plant == neighbourPlant)
                {
                    var (neighbourPerimeter, neighbourArea) = FindPlot(neighbourX, neighbourY, neighbourPlant, plots,
                        alreadyInRegions);
                    perimeter += neighbourPerimeter;
                    area += neighbourArea;
                }
                else
                {
                    perimeter += 1;
                }

            },
            () =>
            {
                // Outside edge fence
                perimeter += 1;
            }
        );

        return (perimeter, area);
    }
}