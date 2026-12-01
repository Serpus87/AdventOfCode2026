using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day1;

public static class Part1
{
    public static int GetSolution(List<int> ids)
    {
        var containers = ContainerService.OrderIds(ids);

        var containersWithThreeHighestCounts = containers.OrderByDescending(x => x.Count).Take(3).ToList();

        var solution = containersWithThreeHighestCounts.MultiplyIds();

        return solution;
    }
}
