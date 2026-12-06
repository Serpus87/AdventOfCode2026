using Shared;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AdventOfCode2026.Day5;

public static class Part2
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

        var hasNumberFindingStagnated = false;
        var numberOfButtonPresses = 1;
        var displays = new List<string> { "0" };

        while (!hasNumberFindingStagnated)
        {
            // get all combinations of numberOfButtonPresses
            var combinationsOfButtonPresses = Combinator.GetAllIndexes(buttonCounter - 1, numberOfButtonPresses);

            foreach (var combination in combinationsOfButtonPresses)
            {
                // todo implement pseudo code:
                // pseudo code
                // press buttons one by one
                // if display exceeds max, add buttons pressed to List of exceedingCombination
                // skip combinations that start with exceeding combination

                microwave.PressButtons(combination);
                if (microwave.Display.Length > 4)
                {
                    microwave.Reset();
                    continue;
                }
                if (!displays.Contains(microwave.Display))
                {
                    displays.Add(microwave.Display);
                }
                microwave.Reset();
            }

            numberOfButtonPresses++;
        }

      

        // sum displays
        foreach (var display in displays)
        {
            solution += int.Parse(display);
        }

        return solution;
    }
}
