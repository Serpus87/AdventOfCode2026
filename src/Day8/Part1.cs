using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day8;

public static class Part1
{
    public static string GetSolution(List<string> input) 
    {
        var seed = input[0].Substring(input[0].IndexOf(' ') + 1, input[0].Length - (input[0].IndexOf(' ') + 1));
        var passwordStart = int.Parse(input[1].Substring(input[1].IndexOf(':') + 2, input[1].Length - (input[1].IndexOf(':') + 2)));
        var indexPasswordStart = passwordStart - 1;
        var passwordLength = int.Parse(input[2].Substring(input[2].IndexOf(':') + 2, input[2].Length - (input[2].IndexOf(':') + 2)));

        var password = PasswordService.FindPassword(seed, indexPasswordStart, passwordLength);
        return password;
    }
}
