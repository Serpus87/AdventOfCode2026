using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day6;

public class NodeRequirement
{
    public int Id { get; set; }
    public Coordinate Coordinate { get; set; }

    public NodeRequirement(int id, Coordinate coordinate)
    {
        Id = id;
        Coordinate = coordinate;
    }
}
