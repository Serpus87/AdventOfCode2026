using System;
using System.Collections.Generic;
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

                for (int squareSize = 1;  squareSize < maxSquareSize; squareSize++)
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

    private static bool IsSquare(char[,] map, int row, int column, int squareSize)
    {
        var isCoordinate1Tree = map[row, column] == Tree;
        var isCoordinate2Tree = map[row + squareSize, column] == Tree;
        var isCoordinate3Tree = map[row, column + squareSize] == Tree;
        var isCoordinate4Tree = map[row + squareSize, column + squareSize] == Tree;

        return isCoordinate1Tree && isCoordinate2Tree && isCoordinate3Tree && isCoordinate4Tree;
    }
}
