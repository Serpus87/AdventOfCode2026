using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day7;

public class Location
{
    public string Label { get; set; }
    public Coordinate? Coordinate { get; private set; }
    public Instruction Instruction { get; set; }
    public bool IsResolved { get; private set; }
    public bool? IsResolvable { get; private set; } = null;

    public Location(string text)
    {
        Instruction = new Instruction(text);
        Label = InstructionService.GetLabel(text);
        Coordinate = Instruction.InstructionCode == InstructionCode.At ? Instruction.InstructionCoordinate : null;
        IsResolved = Coordinate != null;
        IsResolvable = IsResolved ? true : null;
    }

    internal void Resolve(Coordinate coordinate)
    {
        Coordinate = coordinate;
        IsResolved = true;
    }

    public void SetIsResolvable(bool isResolvable)
    {
        IsResolvable = isResolvable;
    }
}
