using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day10;

public class Journey
{
    public Coordinate CurrentPosition { get; private set; }
    public List<Coordinate> Coordinates { get; private set; } = new List<Coordinate>();
    public bool HasEnded { get; private set; } = false;
    public bool HasReachedShelter { get; private set; } = false;

    public Journey(Coordinate robotCoordinate)
    {
        CurrentPosition = robotCoordinate;
        Coordinates.Add(robotCoordinate);
    }

    public void Move(Coordinate nextCoordinate)
    {
        CurrentPosition = nextCoordinate;
        Coordinates.Add(nextCoordinate);
    }

    public void End()
    {
        HasEnded = true;
    }

    public void ReachedShelter()
    {
        HasReachedShelter = true;
        End();
    }

    public List<Coordinate> GetNextCoordinates(char[,] map)
    {
        var nextCoordinates = new List<Coordinate>();

        var surroundingCoordinates = new List<Coordinate>
        {
            new Coordinate(CurrentPosition.Row - 1, CurrentPosition.Column),
            new Coordinate(CurrentPosition.Row + 1, CurrentPosition.Column),
            new Coordinate(CurrentPosition.Row, CurrentPosition.Column - 1),
            new Coordinate(CurrentPosition.Row, CurrentPosition.Column + 1)
        };

        foreach (var surroundingCoordinate in surroundingCoordinates)
        {
            if (map[surroundingCoordinate.Row,surroundingCoordinate.Column] == '#')
            {
                continue;
            }

            if (Coordinates.Any(x=>x.Row == surroundingCoordinate.Row && x.Column==surroundingCoordinate.Column))
            {
                continue;
            }

            nextCoordinates.Add(surroundingCoordinate);
        }

        return nextCoordinates;
    }

    public Journey Clone(Coordinate nextCoordinate)
    {
        var clone = new Journey(nextCoordinate);
        clone.Coordinates.AddRange(Coordinates);

        return clone;
    }
}
