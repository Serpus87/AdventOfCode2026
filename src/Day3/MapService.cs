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
                var maxSquareSize = Math.Min(numberOfRows - startingRow, numberOfColumns - startingColumn);

                for (int squareSize = 1; squareSize < maxSquareSize; squareSize++)
                {
                    var isSquare = IsSquare(map, startingRow, startingColumn, squareSize);

                    if (isSquare)
                    {
                        count++;
                    }

                    var validRotationSizes = GetValidRotationSizes(map, startingRow, startingColumn, squareSize);

                    foreach (var rotationSize in validRotationSizes)
                    {
                        var isRotatedSquare = IsRotatedSquare(map, startingRow, startingColumn, squareSize, rotationSize);

                        if (isRotatedSquare)
                        {
                            count++;
                        }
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

    private static bool IsRotatedSquare(char[,] map, int row, int column, int squareSize, int rotationSize)
    {
        var isCoordinate1Tree = map[row, column] == Tree;
        var isCoordinate2Tree = map[row + squareSize, column - rotationSize] == Tree;
        var isCoordinate3Tree = map[row + rotationSize, column + squareSize] == Tree;
        var isCoordinate4Tree = map[row + squareSize + rotationSize, column + squareSize - rotationSize] == Tree;

        return isCoordinate1Tree && isCoordinate2Tree && isCoordinate3Tree && isCoordinate4Tree;
    }

    private static List<int> GetValidRotationSizes(char[,] map, int row, int column, int squareSize)
    {
        var validRotationsSizes = new List<int>();

        var numberOfRows = map.GetLength(0);
        var numberOfColumns = map.GetLength(1);

        for (int rotationSize = 2; rotationSize < squareSize; rotationSize++)
        {
            if (column - rotationSize < 0 || row + squareSize + rotationSize >= numberOfRows)
            {
                continue;
            }

            validRotationsSizes.Add(rotationSize);
        }

        return validRotationsSizes;
    }
}
