using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day2;

public static class Part1
{
    public static int GetSolution(List<char> labels) // todo may move some stuff
    {
        var startingLabel = 'r';
        var distinctLabels = labels.Distinct().ToList();

        if (!distinctLabels.Any(x => x == startingLabel))
        {
            distinctLabels.Add(startingLabel);
        }

        var waypoints = WaypointService.CreateWaypoints(distinctLabels);
        var distanceMatrix = WaypointService.CreateDistanceMatrix(); // todo generalize for more colors

        var distanceTraveled = 0;

        var currentWaypoint = waypoints.Single(x => x.Label == 'r');

        foreach (var label in labels)
        {
            var nextWaypoint = waypoints.Single(x => x.Label == label);

            distanceTraveled += distanceMatrix[currentWaypoint.Position, nextWaypoint.Position];
            currentWaypoint = nextWaypoint;
        }

        return distanceTraveled;
    }
}
