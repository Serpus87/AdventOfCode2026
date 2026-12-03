using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day2;

public static class WaypointService
{
    public static List<Waypoint> CreateWaypoints(List<char> distinctLabels)
    {
        var waypoints = new List<Waypoint>();

        foreach (var label in distinctLabels)
        {
            waypoints.Add(new Waypoint(label));
        }

        return waypoints;
    }

    public static int[,] CreateDistanceMatrix()
    {
        var distanceMatrix = new int[6, 6];

        for (var startPosition = 0; startPosition < 6; startPosition++)
        {
            for (var endPosition = 0; endPosition < 6; endPosition++)
            {
                var distance = CalculateDistance(startPosition, endPosition);
                distanceMatrix[startPosition, endPosition] = distance;
            }
        }

        return distanceMatrix;
    }

    public static Waypoint GetFurthestWaypoint(Waypoint startingWaypoint, List<Waypoint> remainingWaypoints)
    {
        if (remainingWaypoints.Any(x => x.Label == startingWaypoint.Label))
        {
            return startingWaypoint;
        }

        Waypoint? furthestWaypoint = null;
        var furthestDistance = 0;

        foreach (var remainingWaypoint in remainingWaypoints)
        {
            var distance = CalculateDistance(startingWaypoint.Position, remainingWaypoint.Position);

            if (distance > furthestDistance)
            {
                furthestDistance = distance;
                furthestWaypoint = remainingWaypoint;
            }
        }

        return furthestWaypoint!;
    }

    private static int CalculateDistance(int startPosition, int endPosition)
    {
        if (startPosition == endPosition)
        {
            return 6;
        }

        if (startPosition > endPosition)
        {
            return 6 + endPosition - startPosition;
        }

        return endPosition - startPosition;
    }

    public static List<char> OrderLabels(Waypoint startingWaypoint, List<Waypoint> waypoints, List<char> unorderedLabels) // todo simplify
    {
        var furthestWaypoint = GetFurthestWaypoint(startingWaypoint, waypoints);
        var orderedWaypointLabels = new List<char> { furthestWaypoint.Label };
        var remainingWaypoints = waypoints.Where(x => x.Label != furthestWaypoint.Label).ToList();
        startingWaypoint = furthestWaypoint;

        while (remainingWaypoints.Count > 0)
        {
            furthestWaypoint = GetFurthestWaypoint(startingWaypoint, remainingWaypoints);
            orderedWaypointLabels.Add(furthestWaypoint.Label);
            remainingWaypoints = remainingWaypoints.Where(x => x.Label != furthestWaypoint.Label).ToList();
            startingWaypoint = furthestWaypoint;
        }

        var orderedLabels = new List<char>();

        foreach (var label in orderedWaypointLabels)
        {
            var labels = unorderedLabels.Where(x => x == label).ToList();
            orderedLabels.AddRange(labels);
        }

        return orderedLabels;
    }
}
