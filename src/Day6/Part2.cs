using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AdventOfCode2026.Day6;

public static class Part2
{
    public static string GetSolution(List<string> input, List<NodeRequirement> nodeRequirements, int idOfInterest)
    {
        // pseudoCode
        // 4 corners, therefore max 4*2 = 8 orientations
        //
        // foreach orientation untill solution is found
        // setup coordinates for all nodes
        // add/subtract rows/columns of all nodes until first requirement is met, 
        // check other requirements
        // if all requirements are met, return coordinates of node 2026

        // create all nodes and edges
        var nodes = GridService.SetupNodes(input);

        var areRequirementsMet = false;

        for (int cornerNumber = 0; cornerNumber < 4; cornerNumber++)
        {
            for (int orientationNumber = 0; orientationNumber < 2; orientationNumber++)
            {
                // identify (one of four) corner node (node with only 2 edges), set coordinate (0,0)
                var cornerNode = nodes.Where(x => x.LabelCode == LabelCode.Corner).ToList()[cornerNumber];
                cornerNode.SetCoordinate(new Shared.Coordinate(0, 0));

                GridService.SetupFirstRow(nodes, cornerNumber, orientationNumber);
                GridService.SetupFirstColumn(nodes, cornerNumber, orientationNumber);
                GridService.SetupRestOfGrid(nodes);

                GridService.MoveToMeetFirstRequirement(nodes, nodeRequirements[0]);

                areRequirementsMet = GridService.AreRequirementsMet(nodes, nodeRequirements);

                if (areRequirementsMet)
                {
                    break;
                }

                GridService.ResetNodes(nodes);
            }

            if (areRequirementsMet)
            {
                break;
            }
        }

        var solutionCoordinate = nodes.Single(x => x.Id == idOfInterest).Coordinate;
        var solution = solutionCoordinate.Row.ToString() + "," + solutionCoordinate.Column.ToString();
        return solution;
    }
}
