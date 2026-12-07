using Shared;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace AdventOfCode2026.Day6;

public static class GridService
{
    public static List<Node> SetupNodes(List<string> input)
    {
        var nodes = new List<Node>();

        foreach (var instruction in input) 
        {
            var fromNodeId = int.Parse(instruction.Substring(0, instruction.IndexOf('-')));
            var towardsNodeIds = GetTowardNodeIds(instruction.Substring(instruction.IndexOf('-') + 1, instruction.Length - instruction.IndexOf('-') - 1));

            if (!nodes.Select(x => x.Id).Contains(fromNodeId))
            {
                nodes.Add(new Node(fromNodeId, towardsNodeIds));
            }
            else
            {
                var fromNode = nodes.Single(x=>x.Id == fromNodeId);
                fromNode.UpdateConnections(towardsNodeIds);
            }

            foreach (var towardsNodeId in towardsNodeIds) 
            {
                if (!nodes.Select(x => x.Id).Contains(towardsNodeId))
                {
                    nodes.Add(new Node(towardsNodeId, new List<int> { fromNodeId }));
                }
                else
                {
                    var towardsNode = nodes.Single(x => x.Id == towardsNodeId);
                    towardsNode.UpdateConnection(fromNodeId);
                }
            }
        }

        return nodes;
    }

    internal static void SetupFirstColumn(List<Node> nodes, int cornerNumber, int orientationNumber)
    {
        var cornerNode = nodes.Where(x => x.LabelCode == LabelCode.Corner).ToList()[cornerNumber];
        cornerNode.SetCoordinate(new Shared.Coordinate(0, 0));

        // set coordinates of column 0 to next corner node; each next node is an edge with only 3 edges; next corner node has 2 edges row x
        Node? nextCornerNode = null;
        var currentNode = cornerNode;
        var row = 1;
        while (nextCornerNode == null)
        {
            var coordinate = new Coordinate(row, 0);
            var nextSideNode = GetNextSideNode(nodes, currentNode.Id, orientationNumber);

            if (nextSideNode != null)
            {
                nextSideNode.SetCoordinate(coordinate);
                currentNode = nextSideNode;
                row++;
                continue;
            }

            nextCornerNode = nodes.Where(x => x.LabelCode == LabelCode.Corner && x.Coordinate == null).Single(x => x.Connections.Contains(currentNode.Id));
            nextCornerNode.SetCoordinate(coordinate);
        }
    }

    internal static void SetupFirstRow(List<Node> nodes, int cornerNumber, int orientationNumber)
    {
        var cornerNode = nodes.Where(x => x.LabelCode == LabelCode.Corner).ToList()[cornerNumber];
        cornerNode.SetCoordinate(new Shared.Coordinate(0, 0));

        //-TODO remove duplication
        // set coordinates of row 0 to next corner node; each next node is an edge with only 3 edges; next corner node has 2 edges column y 
        Node? nextCornerNode = null;
        var currentNode = cornerNode;
        var column = 1;
        while (nextCornerNode == null)
        {
            var coordinate = new Coordinate(0, column);
            var nextSideNode = GetNextSideNode(nodes, currentNode.Id, orientationNumber);

            if (nextSideNode != null)
            {
                nextSideNode.SetCoordinate(coordinate);
                currentNode = nextSideNode;
                column++;
                continue;
            }

            nextCornerNode = nodes.Where(x => x.LabelCode == LabelCode.Corner && x.Coordinate == null).Single(x => x.Connections.Contains(currentNode.Id));
            nextCornerNode.SetCoordinate(coordinate);
        }
    }

    private static Node? GetNextSideNode(List<Node> nodes, int currentNodeId, int orientationNumber)
    {
        if (orientationNumber == 0)
        {
            return nodes.Where(x => x.LabelCode == LabelCode.Side && x.Coordinate == null).FirstOrDefault(x => x.Connections.Contains(currentNodeId));
        }

        return nodes.Where(x => x.LabelCode == LabelCode.Side && x.Coordinate == null).LastOrDefault(x => x.Connections.Contains(currentNodeId));
    }

    internal static void SetupRestOfGrid(List<Node> nodes)
    {
        var maxRow = nodes.Where(x => x.Coordinate != null).Max(x => x.Coordinate!.Row);
        var maxColumn = nodes.Where(x => x.Coordinate != null).Max(x => x.Coordinate!.Column);

        // set coordinates moving from (0,0) to (x,y), start with (1,1) as only 1 "central node" is connected to (0,1)
        for (int i = 1; i <= maxRow; i++)
        {
            for (int j = 1; j <= maxColumn; j++)
            {
                var coordinate = new Coordinate(i, j);
                var nodePreviousRow = nodes.Where(x => x.Coordinate != null).Single(x => x.Coordinate!.Row == (i - 1) && x.Coordinate.Column == j);
                var nodePreviousColumn = nodes.Where(x => x.Coordinate != null).Single(x => x.Coordinate!.Row == i && x.Coordinate.Column == (j - 1));
                var nextNode = nodes.Where(x => x.Coordinate == null).Single(x => x.Connections.Contains(nodePreviousRow.Id) && x.Connections.Contains(nodePreviousColumn.Id));

                nextNode.SetCoordinate(coordinate);
            }
        }
    }

    private static List<int> GetTowardNodeIds(string remainingInstruction)
    {
        var towardsNodeIds = new List<int>();

        while (remainingInstruction.Contains(','))
        {
            var nodeId = int.Parse(remainingInstruction.Substring(0, remainingInstruction.IndexOf(',')));
            towardsNodeIds.Add(nodeId);
            remainingInstruction = remainingInstruction.Substring(remainingInstruction.IndexOf(',') + 1, remainingInstruction.Length - remainingInstruction.IndexOf(',') - 1);
        }

        var finalNodeId = int.Parse(remainingInstruction);
        towardsNodeIds.Add(finalNodeId);

        return towardsNodeIds;
    }

    public static void MoveToMeetFirstRequirement(List<Node> nodes, NodeRequirement nodeRequirement)
    {
        var currentCoordinate = nodes.Single(x=>x.Id == nodeRequirement.Id);

        var rowCorrection = nodeRequirement.Coordinate.Row - currentCoordinate!.Coordinate.Row;
        var columnCorrection = nodeRequirement.Coordinate.Column - currentCoordinate!.Coordinate.Column;

        foreach (var node in nodes)
        {
            node.AdjustCoordinate(rowCorrection, columnCorrection);
        }
    }

    public static bool AreRequirementsMet(List<Node> nodes, List<NodeRequirement> nodeRequirements)
    {
        var areRequirementsMet = false;

        foreach (var nodeRequirement in nodeRequirements) 
        {
            var node = nodes.Single(x=>x.Id ==  nodeRequirement.Id);
            areRequirementsMet = node.Coordinate!.Row == nodeRequirement.Coordinate.Row && node.Coordinate.Column == nodeRequirement.Coordinate.Column;

            if (!areRequirementsMet)
            {
                break;
            }
        }

        return areRequirementsMet;
    }

    internal static void ResetNodes(List<Node> nodes)
    {
        foreach (var node in nodes)
        {
            node.ResetCoordinate();
        }
    }
}
