using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Day06;

internal class GuardGallivant
{
    public static int PredictAndCount()
    {
        var input = File.ReadAllLines(@"Day06\input.txt");
        var (map, startX, startY) = ParseInput(input);
        PredictGuardMovement(map, startX, startY, Direction.North);
        return map.VisitedSpacesCount;
    }

    public static (SituationMap map, int startX, int startY) ParseInput(string[] lines)
    {
        // don't include the possible empty line at the end
        var mapHeight = string.IsNullOrEmpty(lines[^1]) ? lines.Length - 1 : lines.Length;
        var mapWidth = lines[0].Length;

        var map = new SituationMap(mapWidth, mapHeight);
        int startX = -1;
        int startY = -1;

        for (var y = 0; y < mapHeight; y++)
        {
            var obstacleX = lines[y].IndexOf('#');
            while (obstacleX >= 0)
            {
                map.AddObstacle(obstacleX, y);
                obstacleX = lines[y].IndexOf('#', obstacleX + 1);
            }

            if (startX < 0)
            {
                startX = lines[y].IndexOf('^');
                startY = y;
            }
        }

        return (map, startX, startY);
    }


    public static void PredictGuardMovement(SituationMap map, int x, int y, Direction facing)
    {
        // don't forget to mark the starting square!
        map.MarkSpaceVisited(x, y);

        (var aheadX, var aheadY, var aheadType) = map.GetAheadCoord(x, y, facing);
        while (aheadType != SpaceType.Outside)
        {
            if (aheadType == SpaceType.Obstacle)
            {
                facing = facing.TurnRight();
            }
            else
            {
                // move forward
                x = aheadX;
                y = aheadY;
                map.MarkSpaceVisited(x, y);
            }

            (aheadX, aheadY, aheadType) = map.GetAheadCoord(x, y, facing);
        }
    }
}

internal class SituationMap
{
    private int _width;
    private int _height;
    private List<int> _obstacleIndexes = new();
    private List<int> _visitedSpaces = new();

    public SituationMap(int width, int height)
    {
        _width = width;
        _height = height;
    }

    public void AddObstacle(int x, int y)
    {
        _obstacleIndexes.Add(GetCoordIndex(x, y));
    }

    public (int aheadX, int aheadY, SpaceType type) GetAheadCoord(int currentX, int currentY, Direction facing)
    {
        (var aheadX, var aheadY) = facing.AheadCoord(currentX, currentY);

        var type = (aheadX < 0 || _width <= aheadX || aheadY < 0 || _height <= aheadY) ? SpaceType.Outside
            : _obstacleIndexes.Contains(GetCoordIndex(aheadX, aheadY)) ? SpaceType.Obstacle
                : SpaceType.Empty;
        
        return (aheadX, aheadY, type);
    }

    public void MarkSpaceVisited(int x, int y)
    {
        if (!_visitedSpaces.Contains(GetCoordIndex(x, y)))
        {
            _visitedSpaces.Add(GetCoordIndex(x, y));
        }
    }

    public int VisitedSpacesCount => _visitedSpaces.Count;

    private int GetCoordIndex(int x, int y)
    {
        return y * _width + x;
    }
}

public abstract class Direction
{
    public static readonly Direction North = new NorthDirection();
    public static readonly Direction East = new EastDirection();
    public static readonly Direction South = new SouthDirection();
    public static readonly Direction West = new WestDirection();

    private Direction(){}

    public abstract (int x, int y) AheadCoord(int currentX, int currentY);
    public abstract Direction TurnRight();

    private class NorthDirection : Direction
    {
        public override (int x, int y) AheadCoord(int currentX, int currentY)
        {
            return (currentX, currentY - 1);
        }

        public override Direction TurnRight()
        {
            return East;
        }
    }

    private class EastDirection : Direction
    {
        public override (int x, int y) AheadCoord(int currentX, int currentY)
        {
            return (currentX + 1, currentY);
        }

        public override Direction TurnRight()
        {
            return South;
        }
    }
    private class SouthDirection : Direction
    {
        public override (int x, int y) AheadCoord(int currentX, int currentY)
        {
            return (currentX, currentY + 1);
        }

        public override Direction TurnRight()
        {
            return West;
        }
    }
    private class WestDirection : Direction
    {
        public override (int x, int y) AheadCoord(int currentX, int currentY)
        {
            return (currentX - 1, currentY);
        }

        public override Direction TurnRight()
        {
            return North;
        }
    }
}

enum SpaceType
{
    Empty,
    Obstacle,
    Outside
}