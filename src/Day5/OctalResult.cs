using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day5;

public class OctalResult
{
    public int Value { get; set; }
    public int Power { get; set; }
    public int Remainder { get; set; }

    public OctalResult(int value, int power, int remainder)
    {
        Value = value;
        Power = power;
        Remainder = remainder;
    }
}
