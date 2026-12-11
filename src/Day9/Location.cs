using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day9;

public class Location
{
    public char Label { get; set; }
    public Coordinate Coordinate { get; init; }
    public TileCode TileCode { get; private set; }
    public ulong Cost { get; private set; }

    public Location(char label, Coordinate coordinate)
    {
        Label = label;
        Coordinate = coordinate;
        SetTileCodeFromLabel();
        SetCostFromTileCode();
    }

    public void UpdateTileCode(TileCode newTileCode)
    {
        TileCode = newTileCode;
        SetCostFromTileCode();
        SetLabelFromTileCode();
    }

    public void TryResolve(List<Location> locations)
    {
        var minRow = locations.Min(x => x.Coordinate.Row);
        var maxRow = locations.Min(x => x.Coordinate.Row);
        var minColumn = locations.Min(x => x.Coordinate.Column);
        var maxColumn = locations.Min(x => x.Coordinate.Column);

        var leftFlowCode = FlowCode.Unknown;
        var rightFlowCode = FlowCode.Unknown;
        var upperFlowCode = FlowCode.Unknown;
        var lowerFlowCode = FlowCode.Unknown;

        if (leftFlowCode == FlowCode.Obstructed && upperFlowCode == FlowCode.Obstructed || rightFlowCode == FlowCode.Flow && lowerFlowCode == FlowCode.Flow)
        {
            UpdateTileCode(TileCode.CornerTraceF);
        }
        if (leftFlowCode == FlowCode.Obstructed && lowerFlowCode == FlowCode.Obstructed || rightFlowCode == FlowCode.Flow && upperFlowCode == FlowCode.Flow)
        {
            UpdateTileCode(TileCode.CornerTraceL);
        }
        if (rightFlowCode == FlowCode.Obstructed && upperFlowCode == FlowCode.Obstructed || leftFlowCode == FlowCode.Flow && lowerFlowCode == FlowCode.Flow)
        {
            UpdateTileCode(TileCode.CornerTrace7);
        }
        if (rightFlowCode == FlowCode.Obstructed && lowerFlowCode == FlowCode.Obstructed || leftFlowCode == FlowCode.Flow && upperFlowCode == FlowCode.Flow)
        {
            UpdateTileCode(TileCode.CornerTraceJ);
        }
        if (leftFlowCode == FlowCode.Flow && rightFlowCode == FlowCode.Flow)
        {
            UpdateTileCode(TileCode.HorizontalTrace);
        }
        if (upperFlowCode == FlowCode.Flow && lowerFlowCode == FlowCode.Flow)
        {
            UpdateTileCode(TileCode.VerticalTrace);
        }
    }

    private void SetTileCodeFromLabel()
    {
        TileCode = Label switch
        {
            '#' => TileCode.Obstruction,
            '.' => TileCode.Damaged,
            '|' => TileCode.VerticalTrace,
            '-' => TileCode.HorizontalTrace,
            'F' => TileCode.CornerTraceF,
            '7' => TileCode.CornerTrace7,
            'L' => TileCode.CornerTraceL,
            'J' => TileCode.CornerTraceJ,
            _ => throw new ArgumentOutOfRangeException($"unknown Label {Label}")
        };
    }

    private void SetLabelFromTileCode()
    {
        Label = TileCode switch
        {
            TileCode.Obstruction => '#',
            TileCode.Damaged => '.',
            TileCode.VerticalTrace => '|',
            TileCode.HorizontalTrace => '-',
            TileCode.CornerTraceF => 'F',
            TileCode.CornerTrace7 => '7',
            TileCode.CornerTraceL => 'L',
            TileCode.CornerTraceJ => 'J',
            _ => throw new ArgumentOutOfRangeException($"unknown TileCode {TileCode}")
        };
    }

    private void SetCostFromTileCode()
    {
        var baseTime = 1;
        var rowTime = Coordinate.Row;
        var columnTime = Coordinate.Column * 1000;

        var timeFactor = (baseTime + rowTime + columnTime);
        var tileFactor = GetTileFactor();

        var cost = (ulong)timeFactor * tileFactor;
        Cost = cost;
    }

    private ulong GetTileFactor()
    {
        return TileCode switch
        {
            TileCode.Obstruction => 0ul,
            TileCode.Damaged => 0ul,
            TileCode.VerticalTrace => 2ul,
            TileCode.HorizontalTrace => 3ul,
            TileCode.CornerTraceF => 5ul,
            TileCode.CornerTrace7 => 7ul,
            TileCode.CornerTraceL => 11ul,
            TileCode.CornerTraceJ => 13ul,
            _ => throw new ArgumentOutOfRangeException($"unknown TileCode {TileCode}")
        };
    }
}
