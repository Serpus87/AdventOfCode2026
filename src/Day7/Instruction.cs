using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day7;

public class Instruction
{
    public string Text { get; set; }
    public InstructionCode InstructionCode { get; set; }
    public List<string> RelatedLocationLabels { get; set; }
    public Coordinate? InstructionCoordinate { get; set; }

    public Instruction(string text)
    {
        Text = text;
        InstructionCode = InstructionService.GetInstructionCode(text);
        RelatedLocationLabels = InstructionService.GetRelatedLocationLabels(text, InstructionCode);
        InstructionCoordinate = InstructionService.GetInstructionCoordinate(text, InstructionCode);
    }
}
