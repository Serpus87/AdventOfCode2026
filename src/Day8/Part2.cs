using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AdventOfCode2026.Day8;

public static class Part2
{
    public static string GetSolution(List<string> input, ulong correction)
    {
        var seed = input[0].Substring(input[0].IndexOf(' ') + 1, input[0].Length - (input[0].IndexOf(' ') + 1));
        var passwordStart = int.Parse(input[1].Substring(input[1].IndexOf(':') + 2, input[1].Length - (input[1].IndexOf(':') + 2)));
        var indexPasswordStart = (ulong)passwordStart - 1;
        indexPasswordStart += correction;
        var passwordLength = int.Parse(input[2].Substring(input[2].IndexOf(':') + 2, input[2].Length - (input[2].IndexOf(':') + 2)));

        var numberOfStepsNeed = PasswordService.CalculateNumberOfStepsNeeded(indexPasswordStart, passwordLength);

        var password = PasswordService.FindPasswordV2(seed, indexPasswordStart, passwordLength, numberOfStepsNeed);
        return password;
    }
}
