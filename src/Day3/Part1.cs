using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day3;

public static class Part1
{
    public static int GetSolution(char[,] map) 
    {
        var solution = MapService.CountSquareTrees(map);

        return solution;
    }
}
