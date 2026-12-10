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
        var buttons = new List<Button>();

        var buttonCounter = 0;
        foreach (var label in input)
        {
            var button = new Button(label, buttonCounter);
            buttons.Add(button);
            buttonCounter++;
        }

        var microwave = new FancyMicrowave(buttons);
        var initialDisplay = new Display(microwave.Display, buttons);

        var displays = new List<Display> { initialDisplay };

        while (displays.Any(x => x.PressableButtons.Count > 0))
        {
            var displayToChooseButtonFrom = displays.First(x => x.PressableButtons.Count > 0);
            microwave.SetDisplay(displayToChooseButtonFrom.Value);

            microwave.PressButton(displayToChooseButtonFrom.PressableButtons[0].Id);

            if (microwave.Display.Length <= 4 && !displays.Select(x => x.Value).Contains(microwave.Display))
            {
                displays.Add(new Display(microwave.Display, buttons));
                Console.WriteLine($"Display {microwave.Display} obtained by {displayToChooseButtonFrom.Value} {displayToChooseButtonFrom.PressableButtons[0].OperatorCode.ToString()} {displayToChooseButtonFrom.PressableButtons[0].Label}");
            }

            displayToChooseButtonFrom.RemoveButtonById(displayToChooseButtonFrom.PressableButtons[0].Id);

            microwave.Reset();
        }

        ////
        //foreach (var display in displays.OrderBy(x=>int.Parse(x.Value)))
        //{
        //    Console.WriteLine(display.Value);      
        //}
        ////

        if (displays.Count != displays.Distinct().ToList().Count)
        {
            throw new ArgumentException("something went wrong");
        }

        var solution = displays.Sum(x => int.Parse(x.Value));

        return solution;
    }
}
