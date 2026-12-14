using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day11;

public class Instruction
{
    public string Label { get; private set; }
    public long Value { get; private set; }
    public InstructionCode Code { get; private set; }
    public Condition? Condition { get; private set; }

    public Instruction(string label)
    {
        Label = label;
        SetInstructionCode();
        SetCondition();
        SetValue();
    }

    public long Apply(long accumulator)
    {
        var isConditionMet = IsConditionMet(accumulator);

        if (isConditionMet)
        {
            if (Code == InstructionCode.Add)
            {
                return accumulator + Value;
            }
            else
            {
                return Value - accumulator;
            }
        }

        return accumulator;
    }

    public List<long> ReverseApply(long accumulator)
    {
        var resultAccumulators = new List<long>();

        var doesAccumulatorMeetCondition = IsConditionMet(accumulator);
        if (!doesAccumulatorMeetCondition)
        {
            resultAccumulators.Add(accumulator);
        }

        long instructionResult;
        if (Code == InstructionCode.Add)
        {
            instructionResult = accumulator - Value;
        }
        else
        {
            instructionResult = Value - accumulator;
        }

        var doesInstructionResultMeetCondition = IsConditionMet(instructionResult);
        if (doesInstructionResultMeetCondition)
        {
            resultAccumulators.Add(instructionResult);
        }

        return resultAccumulators;
    }

    private bool IsConditionMet(long accumulator)
    {
        if (Condition == null)
        {
            return true;
        }

        return Condition.Evaluate(accumulator);
    }

    private void SetCondition()
    {
        if (Label.Contains("if"))
        {
            var conditionLabel = Label.Substring(Label.IndexOf("if"), Label.Length - Label.IndexOf("if"));
            Condition = new Condition(conditionLabel);
        }
        else
        {
            Condition = null;
        }
    }

    private void SetInstructionCode()
    {
        if (Label.Contains("= acc +"))
        {
            Code = InstructionCode.Add;
        }
        else
        {
            Code = InstructionCode.SubtractFrom;
        }
    }

    private void SetValue()
    {
        if (Code == InstructionCode.Add)
        {
            if (Condition != null)
            {
                Value = long.Parse(Label.Substring(Label.IndexOf('+') + 1, Label.IndexOf("if") - (Label.IndexOf('+') + 1)));
            }
            else
            {
                Value = long.Parse(Label.Substring(Label.IndexOf('+') + 1, Label.Length - (Label.IndexOf('+') + 1)));
            }
        }
        else
        {
            Value = long.Parse(Label.Substring(Label.IndexOf('=') + 1, Label.IndexOf("- acc") - (Label.IndexOf('=') + 1)));
        }
    }
}
