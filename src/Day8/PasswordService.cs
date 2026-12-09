using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day8;

public static class PasswordService
{
    public static string FindPassword(string seed, int indexPasswordStart, int passwordLength)
    {
        var isStartRequirementMet = false;
        var isLengthRequirementMet = false;

        var step = 0;
        var extendedSeed = seed;
        while (!(isStartRequirementMet && isLengthRequirementMet))
        {
            var seedExtension = GetSeedExtension(extendedSeed, step);
            extendedSeed += seedExtension;

            isLengthRequirementMet = step >= passwordLength;
            isStartRequirementMet = extendedSeed.Length >= (indexPasswordStart + passwordLength);

            step++;
        }

        var password = extendedSeed.Substring(indexPasswordStart, passwordLength);

        return password;
    }

    private static string GetSeedExtension(string extendedSeed, int step)
    {
        var stringToReverse = extendedSeed.Substring(step, step + 1);
        return new string(stringToReverse.Reverse().ToArray());
    }
}
