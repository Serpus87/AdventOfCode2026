using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day9;

public static class Mapservice
{
    public static List<Location> GetLocations(char[,] map)
    {
        var locations = new List<Location>();

        var numberOfRows = map.GetLength(0);
        var numberOfColumns = map.GetLength(1);


        for (int row = 0; row < numberOfRows; row++)
        {
            for (int column = 0; column < numberOfColumns; column++)
            {
                var location = new Location(map[row, column], new Shared.Coordinate(row, column));
                locations.Add(location);
            }
        }

        return locations;
    }

    public static void Resolve(List<Location> locations)
    {
        var locationsResolvedCount = locations.Count(x => x.TileCode != TileCode.Damaged); ;
        var locationsResolvedLastRound = 0;

        while (locationsResolvedCount != locationsResolvedLastRound) 
        {
            locationsResolvedLastRound = locationsResolvedCount;

            foreach (var locationToResolve in locations.Where(x=>x.TileCode == TileCode.Damaged))
            {
                locationToResolve.TryResolve(locations);
            }

            locationsResolvedCount = locations.Count(x => x.TileCode != TileCode.Damaged);
        }
    }

    internal static void Repair(List<Location> locations)
    {
        throw new NotImplementedException();
    }
}
