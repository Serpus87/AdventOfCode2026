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
        return solution; // TODO 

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

        var numberOfRoundsWithoutNewDisplay = 0;
        var exceedingCombinations = new List<string>();

        while (!hasNumberFindingStagnated)
        {
            // get all combinations of numberOfButtonPresses
            var combinationsOfButtonPresses = Combinator.GetAllIndexes(buttonCounter - 1, numberOfButtonPresses); // todo make this smarter (e.g. always start with addition; second should never be [bksp]; per column certain options;)
            var currentDisplaysFound = int.Parse(displays.Count.ToString());

            foreach (var combination in combinationsOfButtonPresses)
            {
                // todo implement pseudo code:
                // pseudo code
                // press buttons one by one
                // if display exceeds max, add buttons pressed to List of exceedingCombination
                // skip combinations that start with exceeding combination
                microwave.Reset();

                var combinationString = string.Empty;
                var combinationDisplays = new List<string> { microwave.Display.ToString() };
                foreach (var buttonId in combination)
                {
                    microwave.PressButton(buttonId);
                    combinationString += buttonId;

                    if (combinationDisplays.Contains(microwave.Display))
                    {
                        //exceedingCombinations.Add(combinationString);
                        break;
                    }
                    if (microwave.Display.Length > 4)
                    {
                        //exceedingCombinations.Add(combinationString);
                        break;
                    }
                    if (!displays.Contains(microwave.Display))
                    {
                        displays.Add(microwave.Display);
                        numberOfRoundsWithoutNewDisplay = 0;
                    }
                }
            }

            if (displays.Count == currentDisplaysFound)
            {
                numberOfRoundsWithoutNewDisplay++;

                if (numberOfRoundsWithoutNewDisplay > 0)
                {
                    hasNumberFindingStagnated = true;
                }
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
