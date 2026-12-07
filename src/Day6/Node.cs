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
        UpdateLabelCode();
    }

    public void SetCoordinate(Coordinate coordinate)
    {
        Coordinate = coordinate;
    }

    public void UpdateConnections(List<int> otherIds)
    {
        foreach (int otherId in otherIds)
        {
            if (!Connections.Contains(otherId))
            {
                AddConnection(otherId);
            }
        }
    }

    public void UpdateConnection(int otherId)
    {
        if (!Connections.Contains(otherId))
        {
            AddConnection(otherId);
        }
    }

    private void AddConnection(int otherId)
    {
        Connections.Add(otherId);
        UpdateLabelCode();
    }

    private void UpdateLabelCode()
    {
        if (Connections.Count == 4)
        {
            LabelCode = LabelCode.Central;
        }
        if (Connections.Count == 3)
        {
            LabelCode = LabelCode.Side;
        }
        if (Connections.Count < 3)
        {
            LabelCode = LabelCode.Corner;
        }
    }

    internal void AdjustCoordinate(int rowCorrection, int columnCorrection)
    {
        Coordinate = new Coordinate(Coordinate!.Row + rowCorrection, Coordinate.Column + columnCorrection);
    }

    internal void ResetCoordinate()
    {
        Coordinate = null;
    }
}
