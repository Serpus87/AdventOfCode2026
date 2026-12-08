using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day7;

public static class InstructionService
{
    public static string GetLabel(string text)
    {
        return text.Substring(0, text.IndexOf(' '));
    }

    public static InstructionCode GetInstructionCode(string text)
    {
        if (text.Contains("at"))
        {
            return InstructionCode.At;
        }
        if (text.Contains("from"))
        {
            return InstructionCode.From;
        }
        if (text.Contains("between"))
        {
            return InstructionCode.Between;
        }

        throw new ArgumentOutOfRangeException($"Can't get instructionCode from {text}");
    }

    public static Coordinate? GetInstructionCoordinate(string text, InstructionCode instructionCode)
    {
        return instructionCode switch
        {
            InstructionCode.At => new Coordinate(
                int.Parse(text.Substring(text.IndexOf("at") + 2, text.IndexOf(",") - (text.IndexOf("at") + 2))),
                int.Parse(text.Substring(text.IndexOf(",") + 1, text.Length - (text.IndexOf(",") + 1)))
                ),
            InstructionCode.From => GetFromInstructionCodeCoordinate(text),
            InstructionCode.Between => null,
            _ => throw new ArgumentOutOfRangeException($"unknown InstructionCode {instructionCode}")
        };
    }

    public static List<string> GetRelatedLocationLabels(string text, InstructionCode instructionCode)
    {
        return instructionCode switch
        {
            InstructionCode.At => new List<string>(),
            InstructionCode.From => new List<string>()
            {
                text.Substring(text.IndexOf("from") + 5, text.Length - (text.IndexOf("from") + 5))
            },
            InstructionCode.Between => new List<string>()
            {
                text.Substring(text.IndexOf("between") + 8, text.IndexOf(" and") - (text.IndexOf("between") + 8)),
                text.Substring(text.IndexOf("and") + 4, text.Length - (text.IndexOf("and") + 4))
            },
            _ => throw new ArgumentOutOfRangeException($"unknown InstructionCode {instructionCode}")
        };
    }

    private static Coordinate GetFromInstructionCodeCoordinate(string text)
    {
        if (text.Count('+') == 2)
        {
            return new Coordinate(
                int.Parse(text.Substring(text.IndexOf("+") + 1, text.IndexOf(",") - (text.IndexOf("+") + 1))),
                int.Parse(text.Substring(text.IndexOf(",+") + 2, text.IndexOf(" from") - (text.IndexOf(",+") + 2)))
                );
        }
        if (text.Count('-') == 2)
        {
            return new Coordinate(
                -int.Parse(text.Substring(text.IndexOf("-") + 1, text.IndexOf(",") - (text.IndexOf("-") + 1))),
                -int.Parse(text.Substring(text.IndexOf(",-") + 2, text.IndexOf(" from") - (text.IndexOf(",-") + 2)))
                );
        }
        if (text.IndexOf('-') < text.IndexOf('+'))
        {
            return new Coordinate(
                 -int.Parse(text.Substring(text.IndexOf("-") + 1, text.IndexOf(",") - (text.IndexOf("-") + 1))),
                 int.Parse(text.Substring(text.IndexOf("+") + 1, text.IndexOf(" from") - (text.IndexOf("+") + 1)))
                 );
        }

        // temp
        var firstNumberStartIndex = text.IndexOf("+") + 1;
        var firstNumberEndIndex = text.IndexOf(",");
        var firstNumberLength = firstNumberEndIndex - firstNumberStartIndex;
        var firstNumber = text.Substring(firstNumberStartIndex, firstNumberLength);

        var secondNumberStartIndex = text.IndexOf("-") + 1;
        var secondNumberEndIndex = text.IndexOf(" from");
        var secondNumberLength = secondNumberEndIndex - secondNumberStartIndex;
        var secondNumber = text.Substring(secondNumberStartIndex, secondNumberLength);
        // temp

        return new Coordinate(
                int.Parse(text.Substring(text.IndexOf("+") + 1, text.IndexOf(",") - (text.IndexOf("+") + 1))),
                -int.Parse(text.Substring(text.IndexOf("-") + 1, text.IndexOf(" from") - (text.IndexOf("-") + 1)))
                );
    }

    internal static Coordinate Apply(Instruction instruction, List<Location> relatedLocations)
    {
        return instruction.InstructionCode switch
        {
            InstructionCode.At => throw new ArgumentException($"InstructionCode {instruction.InstructionCode} cannot be applied."),
            InstructionCode.From => ApplyFrom(instruction.InstructionCoordinate!, relatedLocations.Single().Coordinate!),
            InstructionCode.Between => ApplyBetween(relatedLocations),
            _ => throw new ArgumentOutOfRangeException(nameof(instruction)),
        };
    }

    private static Coordinate ApplyFrom(Coordinate instructionCoordinate, Coordinate fromCoordinate)
    {
        return new Coordinate(fromCoordinate.Row + instructionCoordinate.Row, fromCoordinate.Column + instructionCoordinate.Column);
    }

    private static Coordinate ApplyBetween(List<Location> relatedLocations)
    {
        var newRow = (relatedLocations[0].Coordinate!.Row + relatedLocations[1].Coordinate!.Row) / 2;
        var newColumn = (relatedLocations[0].Coordinate!.Column + relatedLocations[1].Coordinate!.Column) / 2;
        return new Coordinate(newRow, newColumn);
    }
}
