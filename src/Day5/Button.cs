using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AdventOfCode2026.Day5;

public class Button
{
    public int Id { get; set; }
    public string Label { get; set; }
    public OperatorCode OperatorCode {  get; set; }
    public int? Numbers { get; set; }
    public (int, int)? ReplacementNumbers { get; set; }

    public Button(string label, int id)
    {
        Id = id;
        Label = label;
        OperatorCode = GetOperatorCode(label);
        Numbers = GetValue(label);
        ReplacementNumbers = GetReplacementValues(label);
    }

    public string ApplyOperator(string startDisplay)
    {
        return OperatorCode switch
        {
            OperatorCode.Append => Append(startDisplay, Numbers!.Value),
            OperatorCode.Multiply => (int.Parse(startDisplay) * Numbers!.Value).ToString(),
            OperatorCode.Divide => (int.Parse(startDisplay) / Numbers!.Value).ToString(),
            OperatorCode.Replace => startDisplay.Replace(ReplacementNumbers!.Value.Item1.ToString(), ReplacementNumbers.Value.Item2.ToString()),
            OperatorCode.OctalReplace => OctalReplace(startDisplay),
            OperatorCode.Remove => Remove(startDisplay),
            _ => throw new NotImplementedException()
        };
    }

    private static string Remove(string startDisplay)
    {
        if (startDisplay.Length == 1) 
        {
            return "0";
        }

        return startDisplay.Substring(0, startDisplay.Length - 1);
    }

    private string OctalReplace(string startDisplay)
    {
        throw new NotImplementedException();
    }

    private static string Append(string startDisplay, int value)
    {
        if (int.Parse(startDisplay) == 0) 
        {
            return value.ToString();
        }

        return startDisplay + value.ToString();
    }

    private static OperatorCode GetOperatorCode(string label)
    {
        if (label.Contains('*'))
        {
            return OperatorCode.Multiply;
        }
        if (label.Contains('/'))
        {
            return OperatorCode.Divide;
        }
        if (label.Contains("->"))
        {
            return OperatorCode.Replace;
        }
        if (label == "[oct]")
        {
            return OperatorCode.OctalReplace;
        }
        if (label == "[bksp]")
        {
            return OperatorCode.Remove;
        }
        return OperatorCode.Append;
    }

    private (int, int)? GetReplacementValues(string label)
    {
        if (OperatorCode != OperatorCode.Replace) 
        {
            return null;
        }

        var firstValue = 0;
        var secondValue = 0;

        return (firstValue, secondValue);
    }

    private int? GetValue(string label)
    {
        return OperatorCode switch
        {
            OperatorCode.Append => int.Parse(label.Substring(label.IndexOf('[') + 1, label.Length - 1)),
            OperatorCode.Multiply => int.Parse(label.Substring(label.IndexOf('*') + 1, label.Length - 1)),
            OperatorCode.Divide => int.Parse(label.Substring(label.IndexOf('\\') + 1, label.Length - 1)),
            OperatorCode.Replace => null,
            OperatorCode.OctalReplace => null,
            OperatorCode.Remove => null,
            _ => null
        };
    }
}
