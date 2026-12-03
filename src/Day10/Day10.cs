using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Numerics;
using System.Reflection;
using System.Security.Principal;
using System.Text;

namespace AdventOfCode2026.Day10;

/// <summary>
///
/// </summary>
public static class Day10
{
    public static void GetSolution()
    {
        // read file
        //var input = Shared.InputReader.GetListOfCharFromFile(3, "PuzzleInput.txt");

        var part1Solution = Part1.GetSolution();

        Console.WriteLine($"Day 10 - Part 1 - Solution: {part1Solution}");

        var part2Solution = Part2.GetSolution();

        Console.WriteLine($"Day 10 - Part 2 - Solution: {part2Solution}");
    }
}
