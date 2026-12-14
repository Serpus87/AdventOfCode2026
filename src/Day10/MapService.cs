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

    private static char[,] GetMap(List<string> lineBlock)
    {
        var numberOfRows = lineBlock.Count;
        var numberOfColumns = lineBlock[0].LastIndexOf('#');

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

        return lineBlocks;
    }
}
