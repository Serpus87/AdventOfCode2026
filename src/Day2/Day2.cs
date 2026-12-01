using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Numerics;
using System.Reflection;
using System.Security.Principal;
using System.Text;

namespace AdventOfCode2026.Day2;

/// <summary>
/// 
/// </summary>
public static class Day2
{
    public static void GetSolution()
    {
        // read file
        var part1Solution = Part1.GetSolution();

        Console.WriteLine($"Day 1 - Part 1 - Solution: {part1Solution}");

        var part2Solution = Part2.GetSolution();

        Console.WriteLine($"Day 1 - Part 2 - Solution: {part2Solution}");
    }
}
