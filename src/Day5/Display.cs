using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day5;

public class Display
{
    public string Value { get; init; }
    public List<Button> PressableButtons { get; private set; }

    public Display(string value, List<Button> pressableButtons)
    {
        Value = value;
        PressableButtons = pressableButtons;
    }

    public void RemoveButtonById(int id)
    {
        var buttonRemoved = PressableButtons.Where(x => x.Id != id).ToList();
        PressableButtons = buttonRemoved;
    }
}
