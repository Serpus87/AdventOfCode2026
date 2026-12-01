using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day1;

public static class Part2
{
    public static int GetSolution(List<int> ids)
    {
        var containers = ContainerService.OrderIds(ids);

        var containersWithThreeLowestCounts = containers.OrderBy(x => x.Count).Take(3).ToList();

        var solution = containersWithThreeLowestCounts.MultiplyIds();

        return solution;
    }
}
