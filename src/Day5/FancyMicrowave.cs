using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day5;

public class FancyMicrowave
{
    public string Display { get; private set; }
    public List<Button> Buttons { get; set; }

    public FancyMicrowave(List<Button> buttons)
    {
        Buttons = buttons;
        Display = "0";
    }

    public void PressButtons(int[] buttonIds)
    {
        for (int i = 0; i < buttonIds.Length; i++)
        {
            var buttonId = buttonIds[i];
            PressButton(buttonId);
        }
    }

    public void PressButtons(string buttonIds)
    {
        for (int i = 0; i < buttonIds.Length; i++)
        {
            var buttonId = int.Parse(buttonIds[i].ToString());
            PressButton(buttonId);
        }
    }

    public void PressButton(int buttonId)
    {
        var button = Buttons.Single(x=>x.Id == buttonId);

        Display = button.ApplyOperator(Display);
    }

    public void SetDisplay(string display)
    {
        Display = display;
    }

    public void Reset()
    {
        Display = "0";
    }
}
