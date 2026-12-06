using Shared;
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
            buttons.Add(button);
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

    private static List<int[]> GetCombinationsOfAtMostThreeButtonPresses(int buttonCounter)
    {
        var combinations = new List<int[]>();
        var maxNumber = buttonCounter - 1;

        var combinationsWithOneButtonPress = Combinator.GetAllIndexes(maxNumber, 1);
        var combinationsWithTwoButtonPress = Combinator.GetAllIndexes(maxNumber, 2);
        var combinationsWithThreeButtonPress = Combinator.GetAllIndexes(maxNumber, 3);

        combinations.AddRange(combinationsWithOneButtonPress);
        combinations.AddRange(combinationsWithTwoButtonPress);
        combinations.AddRange(combinationsWithThreeButtonPress);

        return combinations;
    }
}
