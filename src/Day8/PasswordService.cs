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

    public static string FindPassword(string seed, ulong indexPasswordStart, int passwordLength, int numberOfStepsNeeded)
    {
        var passwordRelevantSeed = string.Empty;
        var extendedSeed = seed;
        var stepSum = 1ul;
        for (int step = 0; step < numberOfStepsNeeded; step++)
        {
            if (stepSum < (ulong)numberOfStepsNeeded)
            {
                var seedExtension = GetSeedExtensionFromCutSeed(extendedSeed, step);
                extendedSeed += seedExtension;
            }
            extendedSeed = extendedSeed.Substring(1, extendedSeed.Length - 1);

            if (step + 2 == numberOfStepsNeeded)
            {
                var seedExtension = GetSeedExtensionFromCutSeed(extendedSeed, step);
                passwordRelevantSeed += seedExtension;
            }

            stepSum += (ulong)step;
        }

        var password = passwordRelevantSeed.Substring(0, passwordLength);
        return password;
    }

    public static string FindPasswordV2(string seed, ulong indexPasswordStart, int passwordLength, int numberOfStepsNeeded)
    {
        var extendedSeed = seed;
        var stepSum = 1ul;
        for (int step = 0; step < numberOfStepsNeeded; step++)
        {
            if (extendedSeed.Length < (2 * numberOfStepsNeeded))
            {
                var seedExtension = GetSeedExtension(extendedSeed, step);
                extendedSeed += seedExtension;
            }

            stepSum += (ulong)step;
        }

        var part1 = extendedSeed.Substring(numberOfStepsNeeded - 1, numberOfStepsNeeded - 1);
        var part2 = extendedSeed.Substring(numberOfStepsNeeded, numberOfStepsNeeded);

        var part1reversed = new string(part1.Reverse().ToArray());
        var part2reversed = new string(part2.Reverse().ToArray());

        var relevantString = part1reversed + part2reversed;
        var relevantStringIndexStart = (stepSum - (ulong)numberOfStepsNeeded + (ulong)seed.Length - 1ul);
        var index = (int)(indexPasswordStart - relevantStringIndexStart);
        var password = relevantString.Substring(index, passwordLength);

        return password;
    }

    internal static int CalculateNumberOfStepsNeeded(ulong indexPasswordStart, int passwordLength)
    {
        var step = 0;
        var stepSum = 1ul;

        while (stepSum < (indexPasswordStart + (ulong)passwordLength))
        {
            step++;
            stepSum += (ulong)step;
        }

        return step;
    }

    private static string GetSeedExtension(string extendedSeed, int step)
    {
        var stringToReverse = extendedSeed.Substring(step, step + 1);
        return new string(stringToReverse.Reverse().ToArray());
    }

    private static string GetSeedExtensionFromCutSeed(string extendedSeed, int step)
    {
        var stringToReverse = extendedSeed.Substring(0, step + 1);
        return new string(stringToReverse.Reverse().ToArray());
    }
}
