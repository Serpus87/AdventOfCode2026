using System;
using System.Collections.Generic;
using System.Text;

namespace Shared;

public static class Combinator
{
    public static List<int[]> GetIndexes(int maxNumber, int numberToDraw)
    {
        var indexes = new List<int[]>();
        //var index = new string('0', countToFill);

        var maxColumn = numberToDraw - 1;
        var array = new int[numberToDraw];
        var oldArray = array;
        indexes.Add(array);

        var columnNumber = 0;

        while (array[0] < maxNumber)
        {
            while (array[columnNumber] < maxNumber)
            {
                if ((columnNumber + 1) <= maxColumn && array[columnNumber + 1] <= array[columnNumber])
                {
                    columnNumber++;
                    continue;
                }

                oldArray = array; // todo extract Clone method
                array = new int[numberToDraw];
                oldArray.CopyTo(array, 0);

                array[columnNumber]++;
                indexes.Add(array);
            }

            // reset columns till the end
            if (columnNumber > 0)
            {
                for (int columnToReset = columnNumber; columnToReset <= maxColumn; columnToReset++)
                {
                    oldArray = array; // todo extract Clone method
                    array = new int[numberToDraw];
                    oldArray.CopyTo(array, 0);

                    array[columnToReset] = array[columnNumber - 1] + 1;
                }

                oldArray = array; // todo extract Clone method
                array = new int[numberToDraw];
                oldArray.CopyTo(array, 0);

                array[columnNumber - 1]++;
                indexes.Add(array);
            }

            while (columnNumber > 0 && array[columnNumber] == maxNumber)
            {
                columnNumber--;
            }
        }

        return indexes;
    }

    public static List<int[]> GetAllIndexes(int maxNumber, int numberToDraw)
    {
        var indexes = new List<int[]>();
        //var index = new string('0', countToFill);
        var lowestColumnNumberToReset = 0;
        var isAllIndexAtMax = false;

        var maxColumn = numberToDraw - 1;
        var array = new int[numberToDraw];
        var oldArray = array;
        indexes.Add(array);

        var columnNumber = 0;

        //while (!array.All(x => x == maxNumber))
        //while (lowestColumnNumberToReset >= 0)
        while (!isAllIndexAtMax)
        {
            while (array[columnNumber] < maxNumber)
            {
                if ((columnNumber + 1) <= maxColumn && array[columnNumber + 1] <= array[columnNumber])
                {
                    columnNumber++;
                    continue;
                }

                oldArray = array; // todo extract Clone method
                array = new int[numberToDraw];
                oldArray.CopyTo(array, 0);

                array[columnNumber]++;
                indexes.Add(array);
                isAllIndexAtMax = array.All(x => x == maxNumber);
            }

            // reset columns till the end
            if (columnNumber > 0)
            {
                lowestColumnNumberToReset = columnNumber;

                while (array[lowestColumnNumberToReset] == maxNumber)
                {
                    oldArray = array; // todo extract Clone method
                    array = new int[numberToDraw];
                    oldArray.CopyTo(array, 0);

                    array[lowestColumnNumberToReset] = 0;
                    lowestColumnNumberToReset--;

                    if (lowestColumnNumberToReset < 0)
                    {
                        break;
                    }
                }

                oldArray = array; // todo extract Clone method
                array = new int[numberToDraw];
                oldArray.CopyTo(array, 0);

                if (lowestColumnNumberToReset >= 0)
                {
                    array[lowestColumnNumberToReset]++;
                    indexes.Add(array);
                    isAllIndexAtMax = array.All(x => x == maxNumber);
                }
            }

            //while (columnNumber > 0 && array[columnNumber] == maxNumber)
            //{
            //    columnNumber--;
            //}
        }

        return indexes;
    }
}
