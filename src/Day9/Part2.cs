using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AdventOfCode2026.Day9;

public static class Part2
{
    public static ulong GetSolution(char[,] map)
    {
        var locations = Mapservice.GetLocations(map);
        Mapservice.Resolve(locations);
        Mapservice.Repair(locations);

        var solution = 0ul;

        foreach (var location in locations)
        {
            solution += location.Cost;
        }

        //Print(map, locations);

        return solution;
    }
}
