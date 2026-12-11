using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day5;

public static class OctalService
{
    public static string OctalReplace(string startDisplay)
    {
        var startNumber = int.Parse(startDisplay);

        var firstOctal = GetFirstOctal(startNumber);
        var remainingNumbers = GetRemainingNumbers(firstOctal);

        var octalReplace = firstOctal.Value.ToString();
        foreach (var number in remainingNumbers)
        {
            octalReplace += number.ToString();
        }

        return octalReplace;
    }

    public static int OctalReplace(int startDisplay)
    {
        var startNumber = startDisplay;

        var firstOctal = GetFirstOctal(startNumber);
        var remainingNumbers = GetRemainingNumbers(firstOctal);

        var octalReplace = firstOctal.Value.ToString();
        foreach (var number in remainingNumbers)
        {
            octalReplace += number.ToString();
        }

        return int.Parse(octalReplace);
    }

    private static OctalResult GetFirstOctal(int startNumber)
    {
        var value = 0;
        var power = 0;
        var remainder = 0;

        while (true)
        {
            var octalPowered = Math.Pow(8, power);

            if (octalPowered <= startNumber)
            {
                power++;
                continue;
            }

            power--;

            value = GetOctalValue(startNumber, power);
            remainder = startNumber - (int)Math.Pow(8, power) * value;
            break;
        }

        return new OctalResult(value, power, remainder);
    }

    private static List<int> GetRemainingNumbers(OctalResult firstOctal)
    {
        var remainingNumbers = new List<int>();
        var value = 0;
        var remainder = firstOctal.Remainder;

        for (var power = firstOctal.Power - 1; power >= 0; power--)
        {
            value = GetOctalValue(remainder, power);
            remainingNumbers.Add(value);

            remainder -= (int)Math.Pow(8, power) * value;
        }

        return remainingNumbers;
    }

    private static int GetOctalValue(int startNumber, int power)
    {
        return (int)(Math.Round(startNumber / Math.Pow(8, power), MidpointRounding.ToNegativeInfinity));
    }
}
