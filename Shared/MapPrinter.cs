using System;
using System.Collections.Generic;
using System.Text;

namespace Shared;

public static class MapPrinter
{
    public static void Print(char[,] map)
    {
        var maxRow = map.GetLength(0);
        var maxColumn = map.GetLength(1);

        for (int i = 0; i < maxRow; i++)
        {
            var lineToPrint = string.Empty;
            for (int j = 0; j < maxColumn; j++)
            {
                lineToPrint += map[i, j];
            }

            Console.WriteLine(lineToPrint);
        }
    }
}
