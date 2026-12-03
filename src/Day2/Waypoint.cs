using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day2;

public class Waypoint
{
    public char Label { get; set; }
    public string Color { get; set; }
    public int Position { get; set; }

    public Waypoint(char label)
    {
        Label = label;
        Color = GetColor(label);
        Position = GetPosition(label);
    }

    private string GetColor(char label)
    {
        return label switch
         {
             'r' => "red",
             'o' => "orange",
             'y' => "yellow",
             'g' => "green",
             'b' => "blue",
             'v' => "violet",
             _ => throw new NotImplementedException()
         };
    }

    private int GetPosition(char waypoint)
    {
        return waypoint switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new NotImplementedException()
        };
    }
}
