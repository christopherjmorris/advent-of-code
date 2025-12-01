using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Structures;

namespace ConsoleApp1.Year2024.Day12;

internal class GardenGroups
{
    public static void PartOne()
    {
        var plots = Grid.ParseFromFile(@"Day12\input.txt");
        var cost = CalculateCost(plots);
        Console.WriteLine(cost);
    }

    public static void PartTwo()
    {
        var plots = Grid.ParseFromFile(@"Day12\input.txt");
        var cost = CalculateCostWithDiscount(plots);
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

    public static int CalculateCostWithDiscount(Grid plots)
    {
        var runningCost = 0;
        var alreadyInRegions = new HashSet<int>();

        plots.ForEachCell((x, y, plant) =>
        {
            var (edges, area) = FindPlotEdges(x, y, plant, plots, alreadyInRegions, new HashSet<int>(), new HashSet<int>(), new HashSet<int>(), new HashSet<int>());
            runningCost += edges * area;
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

    public static (int edgeCount, int area) FindPlotEdges(int x, int y, char plant, Grid plots, HashSet<int> alreadyInRegions,
        HashSet<int> thisRegionTopFences, HashSet<int> thisRegionBottomFences,
        HashSet<int> thisRegionLeftFences, HashSet<int> thisRegionRightFences)
    {
        var index = plots.IndexFromCoord(x, y);
        if (alreadyInRegions.Contains(index))
        {
            return (0, 0);
        }

        alreadyInRegions.Add(index);

        var edges = 0;
        var area = 1;

        // Check top edge
        if (!thisRegionTopFences.Contains(index) //have we already counted the top edge of this cell?
            && !IsPartOfRegion(x, y-1, plots, plant))
        {
            // the top edge has a fence that we haven't counted for this region
            edges += 1;
            // check off all along this edge
            thisRegionTopFences.Add(index);
            for (var edgeX = x - 1; IsPartOfRegion(edgeX, y, plots, plant) && !IsPartOfRegion(edgeX, y - 1, plots, plant); edgeX--)
            {
                thisRegionTopFences.Add(plots.IndexFromCoord(edgeX, y));
            }
            for (var edgeX = x + 1; IsPartOfRegion(edgeX, y, plots, plant) && !IsPartOfRegion(edgeX, y - 1, plots, plant); edgeX++)
            {
                thisRegionTopFences.Add(plots.IndexFromCoord(edgeX, y));
            }
        }

        // Check bottom edge
        if (!thisRegionBottomFences.Contains(index) //have we already counted the bottom edge of this cell?
            && !IsPartOfRegion(x, y+1, plots, plant)) 
        {
            edges += 1;

            thisRegionBottomFences.Add(index);
            for (var edgeX = x - 1; IsPartOfRegion(edgeX, y, plots, plant) && !IsPartOfRegion(edgeX, y + 1, plots, plant); edgeX--)
            {
                thisRegionBottomFences.Add(plots.IndexFromCoord(edgeX, y));
            }
            for (var edgeX = x + 1; IsPartOfRegion(edgeX, y, plots, plant) && !IsPartOfRegion(edgeX, y + 1, plots, plant); edgeX++)
            {
                thisRegionBottomFences.Add(plots.IndexFromCoord(edgeX, y));
            }
        }

        // Check left edge
        if (!thisRegionLeftFences.Contains(index) 
            && !IsPartOfRegion(x - 1, y, plots, plant))
        {
            edges += 1;
            
            thisRegionLeftFences.Add(index);
            for (var edgeY = y - 1; IsPartOfRegion(x, edgeY, plots, plant) && !IsPartOfRegion(x - 1, edgeY, plots, plant); edgeY--)
            {
                thisRegionLeftFences.Add(plots.IndexFromCoord(x, edgeY));
            }
            for (var edgeY = y + 1; IsPartOfRegion(x, edgeY, plots, plant) && !IsPartOfRegion(x - 1, edgeY, plots, plant); edgeY++)
            {
                thisRegionLeftFences.Add(plots.IndexFromCoord(x, edgeY));
            }
        }

        // Check right edge
        if (!thisRegionRightFences.Contains(index)
            && !IsPartOfRegion(x + 1, y, plots, plant))
        {
            edges += 1;

            thisRegionRightFences.Add(index);
            for (var edgeY = y - 1; IsPartOfRegion(x, edgeY, plots, plant) && !IsPartOfRegion(x + 1, edgeY, plots, plant); edgeY--)
            {
                thisRegionRightFences.Add(plots.IndexFromCoord(x, edgeY));
            }
            for (var edgeY = y + 1; IsPartOfRegion(x, edgeY, plots, plant) && !IsPartOfRegion(x + 1, edgeY, plots, plant); edgeY++)
            {
                thisRegionRightFences.Add(plots.IndexFromCoord(x, edgeY));
            }
        }

        plots.ForEachAdjacent(x, y,
            (neighbourX, neighbourY, neighbourPlant) =>
            {
                if (plant == neighbourPlant)
                {
                    var (neighbourEdges, neighbourArea) = FindPlotEdges(neighbourX, neighbourY, neighbourPlant, plots,
                        alreadyInRegions, thisRegionTopFences, thisRegionBottomFences, thisRegionLeftFences, thisRegionRightFences);
                    edges += neighbourEdges;
                    area += neighbourArea;
                }
            },
            () => { }
        );

        return (edges, area);
    }

    private static bool IsPartOfRegion(int neighbourX, int neighbourY, Grid plots, char plant)
    {
        return
            plots.ContainsCoord(neighbourX, neighbourY)
            && plots.GetAt(neighbourX, neighbourY) == plant;
    }
}