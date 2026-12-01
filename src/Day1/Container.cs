using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day1;

internal class Container
{
    public int Id { get; private init; }
    public int Count { get; private set; }

    public Container(int id)
    {
        Id = id;
        Count = 1;
    }

    public void IncrementCount()
    {
        Count++;
    }
}
