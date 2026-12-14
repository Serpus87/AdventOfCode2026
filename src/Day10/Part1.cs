using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day10;

public static class Part1
{
    public static ulong GetSolution(List<string> input) 
    {
        var maps = MapService.GetMaps(input);

        var solution = 1ul;
        foreach (var map in maps) 
        {
            solution *= MapService.GetShortestJourneyLengths(map);
        }

        return solution;
    }
}
