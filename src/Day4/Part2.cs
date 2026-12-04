using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AdventOfCode2026.Day4;

public static class Part2
{
    public static int GetSolution(List<string> barcodeLines)
    {
        var barcode = string.Empty;

        foreach (var barcodeLine in barcodeLines)
        {
            barcode += barcodeLine;
        }

        var solution = 0;
        //var solution = BarcodeService.GetShortestSequenceInstruction(barcode); // todo make it smarter

        // pseudo approach:
        // instead of printing the instructions to match the length of the barcode
        // first match the instructions with barcode.substring(0,instructions.length)
        // if isMatch, increase the instrucitons with 1 set of instructions and again match the instructions with barcode.substring(0,instructions.length)
        // if !isMatch change instructions

        // alternatively start with calculating the min/max number of repetitions based on the counts of the colors

        return solution;
    }
}
