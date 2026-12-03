using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day2;

public static class Part1
{
    public static int GetSolution(string input)
    {
        var distanceMatrix = CreateDistanceMatrix();

        var distanceTraveled = 0;

        var currentWayPoint = 'r'; // todo make WayPoint class
        var currentPosition = GetPosition(currentWayPoint);

        for (var i = 0; i < input.Length; i++)
        {
            var nextWayPoint = input[i];
            var nextPosition = GetPosition(nextWayPoint);

            distanceTraveled += distanceMatrix[currentPosition, nextPosition];
            currentWayPoint = nextWayPoint;
            currentPosition = nextPosition;
        }

        return distanceTraveled;
    }

    private static int[,] CreateDistanceMatrix()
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

    private static int GetPosition(char waypoint)
    {
        return waypoint switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new NotImplementedException()
        };
    }
}
