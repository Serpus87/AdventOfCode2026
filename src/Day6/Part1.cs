using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AdventOfCode2026.Day6;

public static class Part1
{
    public static int GetSolution(List<string> input) 
    {
        // create all nodes and edges
        var nodes = new List<Node>();

        // identify (one of four) corner node (node with only 2 edges), set coordinate (0,0)
        var cornerNode = nodes.First(x => x.LabelCode == LabelCode.Corner);
        cornerNode.SetCoordinate(new Shared.Coordinate(0, 0));

        // set coordinates of row 0 to next corner node; each next node is an edge with only 3 edges; next corner node has 2 edges column y
        var nextCornerReached = false;
        var currentNode = cornerNode;
        var column = 0;
        while (!nextCornerReached) 
        {
            Node? nextSideNode;
            for (var edgeNumber = 0; edgeNumber < currentNode.Connections.Count; edgeNumber++) 
            {
                nextSideNode = nodes.Where(x => x.LabelCode == LabelCode.Side).FirstOrDefault(x => x.Id == currentNode.Connections[edgeNumber]);
                if (nextSideNode != null)
                {
                    break;
                }
            }

        }

        // set coordinates of column x to next corner node; each next node is an edge with only 3 edges; next corner node has 2 edges row x

        // calculate middle of grid (x/2,y/2)

        // set coordinates moving from (0,0) to (x,y), start with (1,1) as only 1 "central node" is connected to (0,1)

        return 0;
    }
}
