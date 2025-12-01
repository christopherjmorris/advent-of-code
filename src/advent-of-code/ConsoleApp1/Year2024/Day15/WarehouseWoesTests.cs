using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Text;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using NUnit.Framework.Internal;

namespace ConsoleApp1.Year2024.Day15;

internal class WarehouseWoesTests
{
    private static string[] ExampleOneWarehouse = new[]
    {
        "########",
        "#..O.O.#",
        "##@.O..#",
        "#...O..#",
        "#.#.O..#",
        "#...O..#",
        "#......#",
        "########",
    };

    private static string[] ExampleOneMoves = new []{ "<^^>>>vv<v>>v<<" };

    private static string[] ExampleOneFinalState = new[]
    {
        "########",
        "#....OO#",
        "##.....#",
        "#.....O#",
        "#.#O@..#",
        "#...O..#",
        "#...O..#",
        "########",
    };

    private void DisplayWarehouseState(WarehouseState state)
    {

        TestContext.Progress.WriteLine("Warehouse State:");
        foreach (var warehouseLine in state.RenderState())
        {
            TestContext.Progress.WriteLine(warehouseLine);
        }
        TestContext.Progress.WriteLine();
    }

    [Test]
    public void ExampleOne()
    {
        var state = WarehouseWoes.ParseMapFromStringArray(ExampleOneWarehouse, 8, 8);

        DisplayWarehouseState(state);

        foreach (var move in WarehouseWoes.ParseMoves(ExampleOneMoves))
        {
            var vec = WarehouseWoes.VecFromMoveChar(move);
            TestContext.Progress.WriteLine($"Moving {move}");
            state.AttemptMove(vec.vecX, vec.vecY);
            DisplayWarehouseState(state);
        }

        Assert.That(state.RenderState(), Is.EqualTo(ExampleOneFinalState));
        
        Assert.That(state.FindAllBoxesGpsValue().Sum(), Is.EqualTo(2028));
    }


    [Test]
    public void WarehouseTwo_HorizontalPushLeftwards_NothingAhead()
    {
        var initialState = new[]
        {
            "##########",
            "##......##",
            "##..@...##",
            "##########"
        };
        var expectedState = new[]
        {
            "##########",
            "##......##",
            "##.@....##",
            "##########"
        };

        var state = WarehouseWoes.ParseMapTwoFromStringArray(initialState, 10, 4);
        state.AttemptHorizontalMove(-1);

        Assert.That(state.RenderState(), Is.EqualTo(expectedState));
    }

    [Test]
    public void WarehouseTwo_HorizontalPushRightwards_NothingAhead()
    {
        var initialState = new[]
        {
            "##########",
            "##......##",
            "##..@...##",
            "##########"
        };
        var expectedState = new[]
        {
            "##########",
            "##......##",
            "##...@..##",
            "##########"
        };

        var state = WarehouseWoes.ParseMapTwoFromStringArray(initialState, 10, 4);
        state.AttemptHorizontalMove(1);

        Assert.That(state.RenderState(), Is.EqualTo(expectedState));
    }

    [Test]
    public void WarehouseTwo_HorizontalPushLeftwards_OneBoxAhead()
    {
        var initialState = new[]
        {
            "##########",
            "##......##",
            "##..[]@.##",
            "##########"
        };
        var expectedState = new[]
        {
            "##########",
            "##......##",
            "##.[]@..##",
            "##########"
        };

        var state = WarehouseWoes.ParseMapTwoFromStringArray(initialState, 10, 4);
        state.AttemptHorizontalMove(-1);

        Assert.That(state.RenderState(), Is.EqualTo(expectedState));
    }

    [Test]
    public void WarehouseTwo_HorizontalPushRightwards_OneBoxAhead()
    {
        var initialState = new[]
        {
            "##########",
            "##......##",
            "##..@[].##",
            "##########"
        };
        var expectedState = new[]
        {
            "##########",
            "##......##",
            "##...@[]##",
            "##########"
        };

        var state = WarehouseWoes.ParseMapTwoFromStringArray(initialState, 10, 4);
        state.AttemptHorizontalMove(1);

        Assert.That(state.RenderState(), Is.EqualTo(expectedState));
    }



    [Test]
    public void WarehouseTwo_VerticalPushUpwards_NothingAhead()
    {
        var initialState = new[]
        {
            "##########",
            "##......##",
            "##..@...##",
            "##########"
        };
        var expectedState = new[]
        {
            "##########",
            "##..@...##",
            "##......##",
            "##########"
        };

        var state = WarehouseWoes.ParseMapTwoFromStringArray(initialState, 10, 4);
        state.AttemptVerticalMove(-1);

        Assert.That(state.RenderState(), Is.EqualTo(expectedState));
    }

    [Test]
    public void WarehouseTwo_VerticalPushDownwards_NothingAhead()
    {
        var initialState = new[]
        {
            "##########",
            "##..@...##",
            "##......##",
            "##########"
        };
        var expectedState = new[]
        {
            "##########",
            "##......##",
            "##..@...##",
            "##########"
        };

        var state = WarehouseWoes.ParseMapTwoFromStringArray(initialState, 10, 4);
        state.AttemptVerticalMove(1);

        Assert.That(state.RenderState(), Is.EqualTo(expectedState));
    }


    [Test]
    public void WarehouseTwo_VerticalPushUpwards_OneBoxAhead()
    {
        var initialState = new[]
        {
            "##########",
            "##......##",
            "##......##",
            "##..[]..##",
            "##..@...##",
            "##########"
        };
        var expectedState = new[]
        {
            "##########",
            "##......##",
            "##..[]..##",
            "##..@...##",
            "##......##",
            "##########"
        };

        var state = WarehouseWoes.ParseMapTwoFromStringArray(initialState, 10, 6);
        state.AttemptVerticalMove(-1);

        Assert.That(state.RenderState(), Is.EqualTo(expectedState));
    }

    [Test]
    public void WarehouseTwo_VerticalPushUpwards_OneBoxAheadAndOneAdjacentBoxNotMoving()
    {
        var initialState = new[]
        {
            "##########",
            "##......##",
            "##......##",
            "##..[]..##",
            "##..@[].##",
            "##########"
        };
        var expectedState = new[]
        {
            "##########",
            "##......##",
            "##..[]..##",
            "##..@...##",
            "##...[].##",
            "##########"
        };

        var state = WarehouseWoes.ParseMapTwoFromStringArray(initialState, 10, 6);
        state.AttemptVerticalMove(-1);

        Assert.That(state.RenderState(), Is.EqualTo(expectedState));
    }

}