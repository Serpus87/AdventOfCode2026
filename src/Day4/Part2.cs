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

        var solution = BarcodeService.GetShortestSequenceInstructionV2(barcode);

        return solution;
    }
}
