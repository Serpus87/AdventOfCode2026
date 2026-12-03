using System;
using System.Collections.Generic;
using System.Text;
using Shared;

namespace AdventOfCode2026.Day3;

public class RotatedCoordinates
{
    public Coordinate Coordinate1 { get; init; }
    public Coordinate Coordinate2 { get; init; }
    public Coordinate Coordinate3 { get; init; }
    public Coordinate Coordinate4 { get; init; }

    public RotatedCoordinates(Coordinate coordinate1, Coordinate coordinate2, Coordinate coordinate3, Coordinate coordinate4)
    {
        Coordinate1 = coordinate1;
        Coordinate2 = coordinate2;
        Coordinate3 = coordinate3;
        Coordinate4 = coordinate4;
    }

    public bool IsValid(char[,] map)
    {
        return IsValid(Coordinate1, map) && IsValid(Coordinate2, map) && IsValid(Coordinate3, map) && IsValid(Coordinate4, map);
    }

    private bool IsValid(Coordinate coordinate, char[,] map)
    {
        var numberOfRows = map.GetLength(0);
        var numberOfColumns = map.GetLength(1);

        return coordinate.Row >= 0 && coordinate.Row < numberOfRows && coordinate.Column >= 0 && coordinate.Column < numberOfColumns;
    }
}
