using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day7;

public static class LocationService
{
    public static void FindLocationOfInterest(List<Location> locations, string labelOfInterest)
    {
        var locationOfInterest = locations.Single(x => x.Label == labelOfInterest);
        TryResolve(locationOfInterest, locations);
    }

    public static void FindAllLocations(List<Location> locations)
    {
        while (locations.Any(x => x.IsResolvable == null))
        {
            if (locations.Count(x => x.IsResolvable == null) == 620)
            {
                var temp = true;
            }
            Console.WriteLine($"{locations.Count(x => x.IsResolvable == null)} locations to determine whether IsResolvable");
            DetermineIsResolvable(locations.First(x => x.IsResolvable == null), locations);
        }

        var resolvableLocations = locations.Where(x => x.IsResolvable!.Value).ToList();

        while (resolvableLocations.Any(x => !x.IsResolved))
        {
            TryResolve(resolvableLocations.First(x => !x.IsResolved), resolvableLocations);
        }
    }

    private static void DetermineIsResolvable(Location locationOfInterest, List<Location> locations)
    {
        var relatedLocations = new List<Location>();
        foreach (var relatedLocationLabel in locationOfInterest.Instruction.RelatedLocationLabels)
        {
            var relatedLocation = locations.SingleOrDefault(x => x.Label == relatedLocationLabel); // TODO locations can have multiple instructions, which also means they can be reverse applied
            if (relatedLocation != null)
            {
                relatedLocations.Add(relatedLocation);
            }
            else
            {
                locationOfInterest.SetIsResolvable(false);
            }
        }

        if (locationOfInterest.IsResolvable == null)
        {
            if (relatedLocations.All(x => x.IsResolvable.GetValueOrDefault()))
            {
                locationOfInterest.SetIsResolvable(true);
                return;
            }
            if (relatedLocations.All(x => x.IsResolvable.HasValue) && relatedLocations.Any(x => x.IsResolvable == false))
            {
                locationOfInterest.SetIsResolvable(false);
            }
        }

        foreach (var unDeterminedLocation in relatedLocations.Where(x => x.IsResolvable == null))
        {
            DetermineIsResolvable(unDeterminedLocation, locations);
        }

        if (locationOfInterest.IsResolvable == null)
        {
            DetermineIsResolvable(locationOfInterest, locations);
        }
        else
        {
            return;
        }
    }

    private static void TryResolve(Location locationOfInterest, List<Location> locations)
    {
        var relatedLocations = GetRelatedLocations(locationOfInterest.Instruction.RelatedLocationLabels, locations);
        var canBeResolved = CanBeResolved(relatedLocations);

        if (canBeResolved)
        {
            ResolveLocationOfInterest(locationOfInterest, relatedLocations);
            return;
        }

        foreach (var unresolvedLocation in relatedLocations.Where(x => !x.IsResolved))
        {
            TryResolve(unresolvedLocation, locations);
        }

        if (!locationOfInterest.IsResolved)
        {
            TryResolve(locationOfInterest, locations);
        }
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
