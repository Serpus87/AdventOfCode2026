using Shared;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace AdventOfCode2026.Day10;

public static class MapService
{
    public static List<char[,]> GetMaps(List<string> input)
    {
        var maps = new List<char[,]>();

        var lineBlocks = GetLineBlocks(input);

        foreach (var lineBlock in lineBlocks)
        {
            var map = GetMap(lineBlock);
            maps.Add(map);
        }

        return maps;
    }

    public static ulong GetShortestJourneyLengths(char[,] map)
    {
        var shortestJourneyLengths = 0ul;
        var robotsCoordinates = GetRobotCoordinates(map);
        var shelterCoordinates = GetShelterCoordinates(map);
        var journeys = new List<Journey>();

        foreach (var robotCoordinate in robotsCoordinates) 
        {
            journeys.Add(new Journey(robotCoordinate));
        }

        foreach (var journey in journeys)
        {
            var paths = new List<Journey> { journey };
            var hasAnyPathReachedShelter = false;

            while (!hasAnyPathReachedShelter)
            {
                foreach (var path in paths.Where(x => !x.HasEnded))
                {
                    if (shelterCoordinates.Any(x => x.Row == path.CurrentPosition.Row && x.Column == path.CurrentPosition.Column))
                    {
                        path.ReachedShelter();
                        hasAnyPathReachedShelter = true;
                        break;
                    }

                    var nextCoordinates = path.GetNextCoordinates(map);

                    if (nextCoordinates.Count == 0)
                    {
                        path.End();
                        continue;
                    }

                    if (nextCoordinates.Count == 1)
                    {
                        path.Move(nextCoordinates.Single());
                        continue;
                    }

                    foreach (var nextCoordinate in nextCoordinates)
                    {
                        var newPath = path.Clone(nextCoordinate);
                        paths.Add(newPath);
                    }

                    path.End();
                    break;
                }
            }

            shortestJourneyLengths += (ulong)paths.First(x => x.HasReachedShelter).Coordinates.Count - 1;
        }

        return (ulong)shortestJourneyLengths;
    }

    private static List<Coordinate> GetShelterCoordinates(char[,] map)
    {
        var shelterCoordinates = new List<Coordinate>();

        var numberOfRows = map.GetLength(0);
        var numberOfColumns = map.GetLength(1);

        for (var i = 0; i < numberOfRows; i++) 
        { 
            for (var j = 0; j < numberOfColumns; j++) 
            {
                if (map[i,j] == 'S')
                {
                    shelterCoordinates.Add(new Coordinate(i, j));
                }
            }
        }

        return shelterCoordinates;
    }

    private static List<Coordinate> GetRobotCoordinates(char[,] map)
    {
        var robotCoordinates = new List<Coordinate>();

        var numberOfRows = map.GetLength(0);
        var numberOfColumns = map.GetLength(1);

        for (var i = 0; i < numberOfRows; i++)
        {
            for (var j = 0; j < numberOfColumns; j++)
            {
                if (map[i, j] == '@')
                {
                    robotCoordinates.Add(new Coordinate(i, j));
                }
            }
        }

        return robotCoordinates;
    }

    private static char[,] GetMap(List<string> lineBlock)
    {
        var numberOfRows = lineBlock.Count;
        var numberOfColumns = lineBlock[0].LastIndexOf('#') + 1;

        var charStruct = new char[numberOfRows, numberOfColumns];

        for (int row = 0; row < numberOfRows; row++)
        {
            for (int column = 0; column < numberOfColumns; column++)
            {
                charStruct[row, column] = lineBlock[row][column];
            }
        }

        return charStruct;
    }

    private static List<List<string>> GetLineBlocks(List<string> input)
    {
        var lineBlocks = new List<List<string>>();
        var lineBlock = new List<string>();

        for (var i = 0; i < input.Count; i++)
        {
            if (input[i].Length != 0)
            {
                lineBlock.Add(input[i]);
            }
            else
            {
                lineBlocks.Add(lineBlock);
                lineBlock = new List<string>();
            }
        }

        lineBlocks.Add(lineBlock);

        return lineBlocks;
    }
}
