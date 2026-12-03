using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AdventOfCode2026.Day2;

public static class Part2
{
    public static int GetSolution(List<char> labels)
    {
        var startingLabel = 'r';
        var distinctLabels = labels.Distinct().ToList();
        var waypointLabels = distinctLabels;

        if (!waypointLabels.Any(x => x == startingLabel))
        {
            waypointLabels.Add(startingLabel);
        }

        var waypoints = WaypointService.CreateWaypoints(waypointLabels);

        var distanceMatrix = WaypointService.CreateDistanceMatrix(); // todo generalize for more colors

        var distanceTraveled = 0;

        var currentWaypoint = waypoints.Single(x => x.Label == 'r');

        var orderedLabels = WaypointService.OrderLabels(currentWaypoint, waypoints, labels);

        foreach (var label in orderedLabels)
        {
            var nextWaypoint = waypoints.Single(x => x.Label == label);

            distanceTraveled += distanceMatrix[currentWaypoint.Position, nextWaypoint.Position];
            currentWaypoint = nextWaypoint;
        }

        return distanceTraveled;
    }
}
