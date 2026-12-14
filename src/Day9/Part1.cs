using AdventOfCode2026.Day9;
using Shared;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day9;

public static class Part1
{
    public static ulong GetSolution(char[,] map) 
    {
        var locations = Mapservice.GetLocations(map);
        Mapservice.Resolve(locations);

        var solution = 0ul;

        foreach ( var location in locations)
        {
            solution += location.Cost;
        }

        //Print(map, locations);

        return solution;
    }

    private static void Print(char[,] map, List<Location> locations)
    {
        foreach (var location in locations)
        {
            map[location.Coordinate.Row, location.Coordinate.Column] = location.Label;
        }

        MapPrinter.Print(map);
    }
}
