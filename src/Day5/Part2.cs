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

        var displays1 = GetDisplaysOriginalAttempt(buttons);
        var solution1 = displays1.Sum(x => int.Parse(x.Value));

        var displays2 = GetDisplaysNewAttempt(buttons);
        var solution2 = displays2.Sum(x => int.Parse(x));

        var displays3 = GetDisplaysAsInt(buttons);
        var solution3 = displays3.Sum();

        return solution3;
    }

    private static List<int> GetDisplaysAsInt(List<Button> buttons)
    {
        var allDisplays = new List<int> { 0 };
        var displaysToPressButtons = new List<int> { 0 };

        while (displaysToPressButtons.Count > 0)
        {
            var newDisplays = new List<int>();
            foreach (var displayToPressButtons in displaysToPressButtons)
            {
                foreach (var button in buttons)
                {
                    var display = button.ApplyOperator(displayToPressButtons);

                    if (!allDisplays.Contains(display) && display < 10000)
                    {
                        allDisplays.Add(display);
                        newDisplays.Add(display);
                    }
                }
            }
            displaysToPressButtons.Clear();
            displaysToPressButtons.AddRange(newDisplays);
        }

        return allDisplays;
    }

    private static List<string> GetDisplaysNewAttempt(List<Button> buttons)
    {
        var allDisplays = new List<string> { "0" };
        var displaysToPressButtons = new List<string> { "0" };

        while (displaysToPressButtons.Count > 0)
        {
            var newDisplays = new List<string>();
            foreach (var displayToPressButtons in displaysToPressButtons)
            {
                foreach (var button in buttons)
                {
                    var display = button.ApplyOperator(displayToPressButtons);

                    if (!allDisplays.Contains(display) && display.Length <= 4)
                    {
                        allDisplays.Add(display);
                        newDisplays.Add(display);
                    }
                }
            }
            displaysToPressButtons.Clear();
            displaysToPressButtons.AddRange(newDisplays);
        }

        return allDisplays;
    }

    private static List<Display> GetDisplaysOriginalAttempt(List<Button> buttons)
    {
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
                //Console.WriteLine($"Display {microwave.Display} obtained by {displayToChooseButtonFrom.Value} {displayToChooseButtonFrom.PressableButtons[0].OperatorCode.ToString()} {displayToChooseButtonFrom.PressableButtons[0].Label}");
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

        return displays;
    }
}
