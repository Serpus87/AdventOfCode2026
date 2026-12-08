using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day7;

public static class LocationService
{
    public static void FindShovel(List<Location> locations)
    {
        var locationOfInterest = locations.Single(x=>x.Label == "SHOVEL") ;
        TryResolve(locationOfInterest, locations);
    }

    private static void TryResolve(Location locationOfInterest, List<Location> locations)
    {
        if (locationOfInterest.IsResolved)
        {
            return;
        }

        var relatedLocations = GetRelatedLocations(locationOfInterest.Instruction.RelatedLocationLabels, locations);
        var canBeResolved = CanBeResolved(relatedLocations);

        if (canBeResolved) 
        {
            ResolveLocationOfInterest(locationOfInterest, relatedLocations);
            return;
        }

        TryResolve(relatedLocations.First(x=>!x.IsResolved),locations);
    }

    private static List<Location> GetRelatedLocations(List<string> relatedLocationLabels, List<Location> locations)
    {
        var relatedLocations = new List<Location>();

        foreach (var relatedLocationLabel in relatedLocationLabels) 
        {
            var relatedLocation = locations.Single(x => x.Label == relatedLocationLabel);
            relatedLocations.Add(relatedLocation);
        }

        return relatedLocations;
    }

    private static bool CanBeResolved(List<Location> relatedLocations)
    {
        return relatedLocations.All(x => x.IsResolved);
    }

    private static void ResolveLocationOfInterest(Location locationOfInterest, List<Location> relatedLocations)
    {
        var coordinate = InstructionService.Apply(locationOfInterest.Instruction, relatedLocations);

        locationOfInterest.Resolve(coordinate);
    }
}
