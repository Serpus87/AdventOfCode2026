using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day11;

public class Condition
{
    public string Label { get; private set; }
    public ConditionCode Code { get; private set; }
    public long Value { get; private set; }

    public Condition(string label)
    {
        Label = label;
        SetConditionCode();
        SetValue();
    }

    public bool Evaluate(long accumulator)
    {
        if (Code == ConditionCode.GreaterThan)
        {
            return accumulator > Value;
        }

        return accumulator < Value;
    }

    private void SetValue()
    {
        if (Code == ConditionCode.GreaterThan)
        {
            Value = long.Parse(Label.Substring(Label.IndexOf('>') + 1, Label.Length - (Label.IndexOf('>') + 1)));
        }
        else
        {
            Value = long.Parse(Label.Substring(Label.IndexOf('<') + 1, Label.Length - (Label.IndexOf('<') + 1)));
        }
    }

    private void SetConditionCode()
    {
        if (Label.Contains('>'))
        {
            Code = ConditionCode.GreaterThan;
        }
        else
        {
            Code = ConditionCode.SmallerThan;
        }
    }
}
