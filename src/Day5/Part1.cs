using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day5;

public static class Part1
{
    public static int GetSolution(List<string> input)
    {
        var solution = 0;

        var buttons = new List<Button>();

        var buttonCounter = 0;
        foreach (var label in input)
        {
            var button = new Button(label, buttonCounter);
            buttonCounter++;
        }

        var microwave = new FancyMicrowave(buttons);

        // get all combinations of at most three button presses
        var combinationsOfAtMostThreeButtonPresses = GetCombinationsOfAtMostThreeButtonPresses(buttonCounter);

        // perform all combinations
        var displays = new List<string> { "0" };

        foreach (var combination in combinationsOfAtMostThreeButtonPresses)
        {
            microwave.PressButtons(combination);
            if (!displays.Contains(microwave.Display)) 
            {
                displays.Add(microwave.Display);
            }
            microwave.Reset();
        }

        // sum displays
        foreach (var display in displays)
        {
            solution += int.Parse(display);
        }

        return solution;
    }

    private static List<string> GetCombinationsOfAtMostThreeButtonPresses(int buttonCounter)
    {
        var combinations = new List<string>();

        return combinations;
    }
}
