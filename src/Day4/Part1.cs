using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day4;

public static class Part1
{
    public static int GetSolution(List<string> barcodes) 
    {
        var solution = 0;

        var counter = 0;
        foreach (var barcode in barcodes)
        {
            solution += BarcodeService.GetShortestSequenceInstruction(barcode);
            counter++;
            Console.WriteLine($"Solved {barcode}: number {counter} of total {barcodes.Count}");
        }

        return solution;
    }
}
