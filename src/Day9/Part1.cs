using AdventOfCode2026.Day9;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day9;

public static class Part1
{
    public static ulong GetSolution(char[,] input) 
    {
        var locations = Mapservice.GetLocations(input);
        Mapservice.Resolve(locations);

        var solution = 0ul;

        foreach ( var location in locations)
        {
            solution += location.Cost;
        }

        return 0ul;
    }
}
