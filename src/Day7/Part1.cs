using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day7;

public static class Part1
{
    public static string GetSolution(List<string> input) 
    {
        var locations = new List<Location>();

        foreach (var instructionText in input) 
        {
            locations.Add(new Location(instructionText));
        }

        var labelOfInterest = "SHOVEL";
        LocationService.FindLocationOfInterest(locations, labelOfInterest);

        var shovelCoordinate = locations.Single(x => x.Label == labelOfInterest).Coordinate;
        var solution = shovelCoordinate!.Row + "," + shovelCoordinate.Column;
        return solution;
    }
}
