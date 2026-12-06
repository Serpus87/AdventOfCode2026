using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day6;

public class Node
{
    public int Id { get; init; }
    public Coordinate? Coordinate { get; private set; }
    public List<int> Connections { get; private set; }
    public LabelCode LabelCode { get; private set; }

    public Node(int id, List<int> connections)
    {
        Id = id;
        Connections = connections;
        LabelCode = UpdateLabelCode();
    }

    public void SetCoordinate(Coordinate coordinate)
    {
        Coordinate = coordinate;
    }

    public void AddConnection(int otherId)
    {
        Connections.Add(otherId);
    }

    private LabelCode UpdateLabelCode()
    {
        if (Connections.Count == 4)
        {
            return LabelCode.Central;
        }
        if (Connections.Count == 3)
        {
            return LabelCode.Side;
        }
        return LabelCode.Corner;
    }
}
