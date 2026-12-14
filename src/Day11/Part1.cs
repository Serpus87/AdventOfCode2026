using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day11;

public static class Part1
{
    public static long GetSolution(List<string> input)
    {
        var accumulator = 2026L;
        foreach (var line in input)
        {
            var instruction = new Instruction(line);
            accumulator = instruction.Apply(accumulator);
        }

        return accumulator;
    }
}
