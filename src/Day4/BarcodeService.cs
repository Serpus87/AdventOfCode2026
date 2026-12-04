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
        //if (distinctColors.Count == barcode.Count(x => x != '?'))
        //{
        //    return distinctColors.Count;
        //}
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
            var barcodeAtIndex = barcode[i];
            var printedbarCodeAtIndex = printedBarcode[i];

            if (barcode[i] == '?')
            {
                continue;
            }
            if (barcode[i] != printedBarcode[i])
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

        var printedBarcode = repeatedInstructions.Substring(0, barcodeLength);

        return printedBarcode;
    }

    private static List<char> GetDistinctColors(string barcode)
    {
        return barcode.Where(x => x != '?').Distinct().ToList();
    }

    private static List<string> GetInstructionCombinations(List<char> distinctColors, int count) // todo move to shared and generalize
    {
        var instructionCombinations = new List<string>();

        var instructionsToShuffle = GetInstructionsToShuffle(distinctColors, count);

        foreach (var instructionToShuffle in instructionsToShuffle) 
        {
            var shuffledInstructions = GetShuffledInstructions(instructionToShuffle);
            instructionCombinations.AddRange(shuffledInstructions);
        }

        return instructionCombinations;
    }

    private static List<string> GetShuffledInstructions(string instructionToShuffle)
    {
        var shuffledInstructions = new List<string>();
        //var maxNumberOfShuffles = Math.Pow(instructionToShuffle.Length, instructionToShuffle.Length);

        // shuffle in all possible ways
        shuffledInstructions = FindPermutation(instructionToShuffle);

        return shuffledInstructions;
    }

    private static List<string> GetInstructionsToShuffle(List<char> distinctColors, int count)
    {
        var instructionsToShuffle = new List<string>();
        var baseInstruction = new string(distinctColors.ToArray());

        if (distinctColors.Count == count)
        {
            instructionsToShuffle.Add(baseInstruction);
            return instructionsToShuffle;
        }

        var countToFill = count - distinctColors.Count;
        var maxNumberOfPossibleInstructionsToShuffle = distinctColors.Count * Factorial(countToFill);

        // create strings to fill
        var stringsToFill = CreateStringsToFillTheDumbWay(distinctColors, countToFill);

        foreach (var stringToFill in stringsToFill)
        {
            // fill string
            var instructionToShuffle = baseInstruction + stringToFill;
            instructionsToShuffle.Add(instructionToShuffle);
        }

        return instructionsToShuffle;
    }

    private static List<string> CreateStringsToFillTheDumbWay(List<char> distinctColors, int countToFill)
    {
        var stringsToFillTheDumbWay = new List<string>();
        var stringToFillTheDumbWay = string.Empty;

        if (distinctColors.Count == 1)
        {
            stringToFillTheDumbWay = new string(distinctColors[0], countToFill);
            stringsToFillTheDumbWay.Add(stringToFillTheDumbWay);
            return stringsToFillTheDumbWay;
        }
        if (distinctColors.Count == 2)
        {
            if (countToFill == 1) 
            {
                for (int i = 0; i < distinctColors.Count; i++)
                {
                    stringToFillTheDumbWay = new string(distinctColors[i], countToFill);
                    stringsToFillTheDumbWay.Add(stringToFillTheDumbWay);
                }
                return stringsToFillTheDumbWay;
            }
            if (countToFill == 2)
            {
                for (int i = 0; i < distinctColors.Count; i++)
                {
                    stringToFillTheDumbWay = new string(distinctColors[i], countToFill);
                    stringsToFillTheDumbWay.Add(stringToFillTheDumbWay);
                }

                stringToFillTheDumbWay = distinctColors[0].ToString() + distinctColors[1];
                stringsToFillTheDumbWay.Add(stringToFillTheDumbWay);
                return stringsToFillTheDumbWay;
            }
            if (countToFill > 2)
            {
                throw new ArgumentException("Need to go dumber and deeper");
            }
        }
        if (distinctColors.Count == 3)
        {
            if (countToFill == 1)
            {
                for (int i = 0; i < distinctColors.Count; i++)
                {
                    stringToFillTheDumbWay = new string(distinctColors[i], countToFill);
                    stringsToFillTheDumbWay.Add(stringToFillTheDumbWay);
                }
                return stringsToFillTheDumbWay;
            }
            if (countToFill == 2)
            {
                for (int i = 0; i < distinctColors.Count; i++)
                {
                    stringToFillTheDumbWay = new string(distinctColors[i], countToFill);
                    stringsToFillTheDumbWay.Add(stringToFillTheDumbWay);
                }


                stringToFillTheDumbWay = distinctColors[0].ToString() + distinctColors[1];
                stringsToFillTheDumbWay.Add(stringToFillTheDumbWay);

                stringToFillTheDumbWay = distinctColors[0].ToString() + distinctColors[2];
                stringsToFillTheDumbWay.Add(stringToFillTheDumbWay);

                stringToFillTheDumbWay = distinctColors[1].ToString() + distinctColors[2];
                stringsToFillTheDumbWay.Add(stringToFillTheDumbWay);
                return stringsToFillTheDumbWay;
            }
            if (countToFill > 2)
            {
                throw new ArgumentException("Need to go dumber and deeper");
            }
        }
        if (distinctColors.Count == 3)
        {
            throw new ArgumentException("Need to go dumber and deeper");
        }

        return stringsToFillTheDumbWay;
    }

    private static int Factorial(int count) // todo move to shared (maybe nuget?)
    {
        if (count == 0)
        {
            throw new ArgumentOutOfRangeException("input needs to be at least 1");
        }
        if (count > 12)
        {
            throw new ArgumentOutOfRangeException("input needs to be at most 12 to prevent overflow");
        }

        var result = 1;

        for (int i = count; i > 0; i--) 
        {
            result *= i;
        }

        return result;
    }

    static void GenPermutation(int i, string s, bool[] used,
                                    List<char> curr, HashSet<string> st)
    {
        if (i == s.Length)
        {
            // Add the permutation to the result set
            st.Add(new string(curr.ToArray()));
            return;
        }

        for (int j = 0; j < s.Length; j++)
        {
            if (!used[j])
            {
                // Mark the character as used
                used[j] = true;
                curr.Add(s[j]);

                // Recurse with the next character
                GenPermutation(i + 1, s, used, curr, st);

                // Backtrack and unmark the character
                used[j] = false;
                curr.RemoveAt(curr.Count - 1);
            }
        }
    }

    static List<string> FindPermutation(string s)
    {
        // To track if a character is used
        bool[] used = new bool[s.Length];
        HashSet<string> st = new HashSet<string>();
        List<char> curr = new List<char>();

        // Start the recursion
        GenPermutation(0, s, used, curr, st);

        // Convert the set to a list
        return new List<string>(st);
    }
}
