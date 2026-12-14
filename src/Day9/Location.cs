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
        var leftFlowCode = GetLeftFlowCode(locations);
        var rightFlowCode = GetRightFlowCode(locations);
        var upperFlowCode = GetUpperFlowCode(locations);
        var lowerFlowCode = GetLowerFlowCode(locations);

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
        if (leftFlowCode == FlowCode.Flow && rightFlowCode == FlowCode.Flow 
            //|| ((leftFlowCode == FlowCode.Flow || rightFlowCode == FlowCode.Flow) && upperFlowCode == FlowCode.Obstructed && lowerFlowCode == FlowCode.Obstructed))
            || (upperFlowCode == FlowCode.Obstructed && lowerFlowCode == FlowCode.Obstructed))
        {
            UpdateTileCode(TileCode.HorizontalTrace);
        }
        if (upperFlowCode == FlowCode.Flow && lowerFlowCode == FlowCode.Flow
            //|| ((upperFlowCode == FlowCode.Flow || lowerFlowCode == FlowCode.Flow) && leftFlowCode == FlowCode.Obstructed && rightFlowCode == FlowCode.Obstructed))
            || (leftFlowCode == FlowCode.Obstructed && rightFlowCode == FlowCode.Obstructed))
        {
            UpdateTileCode(TileCode.VerticalTrace);
        }
    }

    private FlowCode GetLowerFlowCode(List<Location> locations)
    {
        if (Coordinate.Row == locations.Max(x=>x.Coordinate.Row))
        {
            return FlowCode.Obstructed;
        }

        var lowerLocationTileCode = locations.Single(x=>x.Coordinate.Row ==  Coordinate.Row + 1 && x.Coordinate.Column == Coordinate.Column).TileCode;

        var obstructionTileCodes = new List<TileCode> { TileCode.Obstruction, TileCode.CornerTrace7, TileCode.CornerTraceF, TileCode.HorizontalTrace };
        if (obstructionTileCodes.Any(x=>x == lowerLocationTileCode))
        {
            return FlowCode.Obstructed;
        }

        var flowTileCodes = new List<TileCode> { TileCode.VerticalTrace, TileCode.CornerTraceL, TileCode.CornerTraceJ };
        if (flowTileCodes.Any(x => x == lowerLocationTileCode))
        {
            return FlowCode.Flow;
        }

        return FlowCode.Unknown;
    }

    private FlowCode GetUpperFlowCode(List<Location> locations)
    {
        if (Coordinate.Row == 0)
        {
            return FlowCode.Obstructed;
        }

        var upperLocationTileCode = locations.Single(x => x.Coordinate.Row == Coordinate.Row - 1 && x.Coordinate.Column == Coordinate.Column).TileCode;

        var obstructionTileCodes = new List<TileCode> { TileCode.Obstruction, TileCode.CornerTraceJ, TileCode.CornerTraceL, TileCode.HorizontalTrace };
        if (obstructionTileCodes.Any(x => x == upperLocationTileCode))
        {
            return FlowCode.Obstructed;
        }

        var flowTileCodes = new List<TileCode> { TileCode.VerticalTrace, TileCode.CornerTrace7, TileCode.CornerTraceF };
        if (flowTileCodes.Any(x => x == upperLocationTileCode))
        {
            return FlowCode.Flow;
        }

        return FlowCode.Unknown;
    }

    private FlowCode GetRightFlowCode(List<Location> locations)
    {
        if (Coordinate.Column == locations.Max(x => x.Coordinate.Column))
        {
            return FlowCode.Obstructed;
        }

        var rightLocationTileCode = locations.Single(x => x.Coordinate.Row == Coordinate.Row && x.Coordinate.Column == Coordinate.Column + 1).TileCode;

        var obstructionTileCodes = new List<TileCode> { TileCode.Obstruction, TileCode.CornerTraceL, TileCode.CornerTraceF, TileCode.VerticalTrace };
        if (obstructionTileCodes.Any(x => x == rightLocationTileCode))
        {
            return FlowCode.Obstructed;
        }

        var flowTileCodes = new List<TileCode> { TileCode.HorizontalTrace, TileCode.CornerTrace7, TileCode.CornerTraceJ };
        if (flowTileCodes.Any(x => x == rightLocationTileCode))
        {
            return FlowCode.Flow;
        }

        return FlowCode.Unknown;
    }

    private FlowCode GetLeftFlowCode(List<Location> locations)
    {
        if (Coordinate.Column == 0)
        {
            return FlowCode.Obstructed;
        }

        var leftLocationTileCode = locations.Single(x => x.Coordinate.Row == Coordinate.Row && x.Coordinate.Column == Coordinate.Column - 1).TileCode;

        var obstructionTileCodes = new List<TileCode> { TileCode.Obstruction, TileCode.CornerTrace7, TileCode.CornerTraceJ, TileCode.VerticalTrace };
        if (obstructionTileCodes.Any(x => x == leftLocationTileCode))
        {
            return FlowCode.Obstructed;
        }

        var flowTileCodes = new List<TileCode> { TileCode.HorizontalTrace, TileCode.CornerTraceL, TileCode.CornerTraceF };
        if (flowTileCodes.Any(x => x == leftLocationTileCode))
        {
            return FlowCode.Flow;
        }

        return FlowCode.Unknown;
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
