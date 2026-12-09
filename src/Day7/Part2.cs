using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AdventOfCode2026.Day7;

public static class Part2
{
    public static List<Location> GetSolution(List<string> input)
    {
        var locations = new List<Location>();

        foreach (var instructionText in input)
        {
            locations.Add(new Location(instructionText));
        }

        LocationService.FindAllLocations(locations);

        return locations.Where(x=>x.IsResolved).ToList();
    }
}
