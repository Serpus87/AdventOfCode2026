using Shared;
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
        var nodes = GridService.SetupNodes(input);

        // identify (one of four) corner node (node with only 2 edges), set coordinate (0,0)
        var cornerNode = nodes.First(x => x.LabelCode == LabelCode.Corner);
        cornerNode.SetCoordinate(new Shared.Coordinate(0, 0));

        //-TODO remove duplication
        // set coordinates of row 0 to next corner node; each next node is an edge with only 3 edges; next corner node has 2 edges column y 
        Node? nextCornerNode = null;
        var currentNode = cornerNode;
        var column = 1;
        while (nextCornerNode == null)
        {
            var coordinate = new Coordinate(0, column);
            var nextSideNode = nodes.Where(x => x.LabelCode == LabelCode.Side && x.Coordinate == null).FirstOrDefault(x => x.Connections.Contains(currentNode.Id));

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

        // set coordinates of column 0 to next corner node; each next node is an edge with only 3 edges; next corner node has 2 edges row x
        nextCornerNode = null;
        currentNode = cornerNode;
        var row = 1;
        while (nextCornerNode == null)
        {
            var coordinate = new Coordinate(row, 0);
            var nextSideNode = nodes.Where(x => x.LabelCode == LabelCode.Side && x.Coordinate == null).FirstOrDefault(x => x.Connections.Contains(currentNode.Id));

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

        // set coordinates moving from (0,0) to (x,y), start with (1,1) as only 1 "central node" is connected to (0,1)
        for (int i = 1; i <= row; i++)
        {
            for (int j = 1; j <= column; j++)
            {
                var coordinate = new Coordinate(i, j);
                var nodePreviousRow = nodes.Where(x => x.Coordinate != null).Single(x => x.Coordinate!.Row == (i - 1) && x.Coordinate.Column == j);
                var nodePreviousColumn = nodes.Where(x => x.Coordinate != null).Single(x => x.Coordinate!.Row == i && x.Coordinate.Column == (j - 1));
                var nextNode = nodes.Where(x => x.Coordinate == null).Single(x => x.Connections.Contains(nodePreviousRow.Id) && x.Connections.Contains(nodePreviousColumn.Id));

                nextNode.SetCoordinate(coordinate);
            }
        }

        // calculate middle of grid (x/2,y/2)
        var middleCoorindate = new Coordinate(row / 2, column / 2);

        return nodes.Single(x=>x.Coordinate!.Row == middleCoorindate.Row && x.Coordinate.Column == middleCoorindate.Column).Id;
    }
}
