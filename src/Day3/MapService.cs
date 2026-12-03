using Shared;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace AdventOfCode2026.Day3;

public static class MapService
{
    private const char Tree = '#';

    public static int CountSquares(char[,] map)
    {
        int count = 0;
        var numberOfRows = map.GetLength(0);
        var numberOfColumns = map.GetLength(1);


        for (int startingRow = 0; startingRow < numberOfRows; startingRow++)
        {
            for (int startingColumn = 0; startingColumn < numberOfColumns; startingColumn++)
            {
                var maxSquareSize = Math.Min(numberOfRows - startingRow, numberOfColumns - startingColumn);

                for (int squareSize = 1; squareSize < maxSquareSize; squareSize++)
                {
                    var isSquare = IsSquare(map, startingRow, startingColumn, squareSize);

                    if (isSquare)
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }

    public static int CountRotatedSquares(char[,] map)
    {
        int count = 0;
        var numberOfRows = map.GetLength(0);
        var numberOfColumns = map.GetLength(1);

        for (int startingRow = 0; startingRow < numberOfRows; startingRow++)
        {
            for (int startingColumn = 0; startingColumn < numberOfColumns; startingColumn++)
            {
                if (map[startingRow,startingColumn] != Tree) 
                {
                    continue;
                }

                var rotatedCoordinatesList = GetRotatedCoordinatesList(map, startingRow, startingColumn);

                foreach (var rotatedCoordinates in rotatedCoordinatesList)
                {
                    var isRotatedSquare = IsRotatedSquare(map, rotatedCoordinates);

                    if (isRotatedSquare)
                    {
                        count++;
                    }
                }
                
            }
        }

        return count;
    }

    private static bool IsSquare(char[,] map, int row, int column, int squareSize)
    {
        var isCoordinate1Tree = map[row, column] == Tree;
        var isCoordinate2Tree = map[row + squareSize, column] == Tree;
        var isCoordinate3Tree = map[row, column + squareSize] == Tree;
        var isCoordinate4Tree = map[row + squareSize, column + squareSize] == Tree;

        return isCoordinate1Tree && isCoordinate2Tree && isCoordinate3Tree && isCoordinate4Tree;
    }

    private static bool IsRotatedSquare(char[,] map, RotatedCoordinates rotatedCoordinates)
    {
        var isCoordinate1Tree = map[rotatedCoordinates.Coordinate1.Row, rotatedCoordinates.Coordinate1.Column] == Tree;
        var isCoordinate2Tree = map[rotatedCoordinates.Coordinate2.Row, rotatedCoordinates.Coordinate2.Column] == Tree;
        var isCoordinate3Tree = map[rotatedCoordinates.Coordinate3.Row, rotatedCoordinates.Coordinate3.Column] == Tree;
        var isCoordinate4Tree = map[rotatedCoordinates.Coordinate4.Row, rotatedCoordinates.Coordinate4.Column] == Tree;

        return isCoordinate1Tree && isCoordinate2Tree && isCoordinate3Tree && isCoordinate4Tree;
    }

    private static List<RotatedCoordinates> GetRotatedCoordinatesList(char[,] map, int startingRow, int startingColumn)
    {
        var result = new List<RotatedCoordinates>();

        var numberOfRows = map.GetLength(0);
        var numberOfColumns = map.GetLength(1);

        var maxRowDistance = numberOfRows - startingRow;
        var maxColumnDistance = numberOfColumns - startingColumn;

        for (var rowAddition = 1; rowAddition < maxRowDistance; rowAddition++)
        {
            for (var columnAddition = 1; columnAddition < maxColumnDistance; columnAddition++)
            {
                var coordinate1 = new Coordinate(startingRow, startingColumn);
                var coordinate2 = new Coordinate(startingRow + rowAddition, startingColumn + columnAddition);
                var coordinate3 = new Coordinate(coordinate2.Row + rowAddition, coordinate2.Column - columnAddition);
                var coordinate4 = new Coordinate(coordinate3.Row - rowAddition, coordinate3.Column - columnAddition);

                var rotatedCoordinates = new RotatedCoordinates(coordinate1, coordinate2, coordinate3, coordinate4);

                if (rotatedCoordinates.IsValid(map))
                {
                    result.Add(rotatedCoordinates);
                }
            }
        }

        return result;
    }

    //private static bool IsRotatedSquare(char[,] map, int row, int column, int squareSize, int rotationSize)
    //{
    //    var isCoordinate1Tree = map[row, column] == Tree;
    //    var isCoordinate2Tree = map[row + squareSize, column - rotationSize] == Tree;
    //    var isCoordinate3Tree = map[row + rotationSize, column + squareSize] == Tree;
    //    var isCoordinate4Tree = map[row + squareSize + rotationSize, column + squareSize - rotationSize] == Tree;

    //    return isCoordinate1Tree && isCoordinate2Tree && isCoordinate3Tree && isCoordinate4Tree;
    //}

    //private static List<int> GetValidRotationSizes(char[,] map, int row, int column, int squareSize)
    //{
    //    var validRotationsSizes = new List<int>();

    //    var numberOfRows = map.GetLength(0);
    //    var numberOfColumns = map.GetLength(1);

    //    for (int rotationSize = 1; rotationSize <= squareSize; rotationSize++)
    //    {
    //        if (column - rotationSize < 0 || row + squareSize + rotationSize >= numberOfRows)
    //        {
    //            continue;
    //        }

    //        validRotationsSizes.Add(rotationSize);
    //    }

    //    return validRotationsSizes;
    //}
}
