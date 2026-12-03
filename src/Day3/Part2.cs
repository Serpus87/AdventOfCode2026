using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AdventOfCode2026.Day3;

public static class Part2
{
    public static int GetSolution(char[,] map)
    {
        var squaresCount = MapService.CountSquares(map);
        var rotatedSquaresCount = MapService.CountRotatedSquares(map);

        var solution = squaresCount + rotatedSquaresCount;
        return solution;
    }
}
