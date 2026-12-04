using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day4;

public static class BarcodeService
{
    public static int GetShortestSequenceInstruction(string barcode)
    {
        var shortestSequenceInstruction = 0;

        // get distinct colors from barcode
        var distinctColors = GetDistinctColors(barcode);

        // early return
        if (distinctColors.Count is 0 or 1) 
        {
            return 1;
        }
        if (distinctColors.Count == barcode.Length)
        {
            return barcode.Length;
        }

        var minimumInstructionLength = distinctColors.Count;
        while (minimumInstructionLength < barcode.Length)
        {
            // get all possible combinations of distinct colors
            var instructionCombinations = GetInstructionCombinations(distinctColors, minimumInstructionLength);

            // print combination and check if barcode can be printed, if true return
            foreach (var instruction in instructionCombinations)
            {
                var printedBarcode = GetPrintedBarcode(instruction, barcode.Length);
                var isMatch = IsMatch(printedBarcode, barcode);

                if (isMatch)
                {
                    return instruction.Length;
                }
            }

            // else get all possible combinations of distinct colors + 1
            minimumInstructionLength++;
        }

        return shortestSequenceInstruction;
    }

    private static bool IsMatch(string printedBarcode, string barcode)
    {
        for (var i = 0; i < barcode.Length; i++)
        {
            if (barcode[i] == '?')
            {
                continue;
            }
            if(barcode[i] != printedBarcode[i])
            {
                return false;
            }
        }

        return true;
    }

    private static string GetPrintedBarcode(string instruction, int barcodeLength)
    {
        var repeatedInstructions = instruction;

        while (repeatedInstructions.Length < barcodeLength)
        {
            repeatedInstructions += instruction;
        }

        var printedBarcode = repeatedInstructions.Substring(0, barcodeLength - 1);

        return printedBarcode;
    }

    private static List<char> GetDistinctColors(string barcode)
    {
        return barcode.Where(x => x != '?').Distinct().ToList();
    }

    private static List<string> GetInstructionCombinations(List<char> distinctColors, int count) // todo move to shared and generalize
    {
        var instructionCombinations = new List<string>();

        var tempToGetTheBallRolling = new string(distinctColors.ToArray()); // todo  replace with implementation
        if (tempToGetTheBallRolling.Length < count)
        {
            var stringLengthToAdd = tempToGetTheBallRolling.Length - count;
            var stringToAdd = new string(distinctColors[0], stringLengthToAdd);
            tempToGetTheBallRolling += stringToAdd;
        }

        instructionCombinations.Add(tempToGetTheBallRolling);

        return instructionCombinations;
    }
}
