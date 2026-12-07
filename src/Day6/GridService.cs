using System;
using System.Collections.Generic;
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
}
