using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;

namespace AdventOfCode2026.Day9;

/// <summary>
///
/// </summary>
public static class Day9
{
    public static void GetSolution()
    {
        // read file
        var input = Shared.InputReader.GetCharStructFromFile($"Day9\\PuzzleInput.txt");
        //var input = Shared.InputReader.GetCharStructFromFile($"Day9\\Examples\\Example4.txt");

        var part1Solution = Part1.GetSolution(input);

        Console.WriteLine($"Day 9 - Part 1 - Solution: {part1Solution}");

        var part2Solution = Part2.GetSolution();

        Console.WriteLine($"Day 9 - Part 2 - Solution: {part2Solution}");
    }
}
