using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Day1;

public static class ContainerService
{
    public static List<Container> OrderIds(List<int> ids)
    {
        var containers = new List<Container>();
        var orderedIds = new List<int>();

        foreach (var id in ids)
        {
            if (orderedIds.Any(x => x == id))
            {
                var container = containers.Single(x => x.Id == id);
                container.IncrementCount();
            }
            else
            {
                var container = new Container(id);
                containers.Add(container);
                orderedIds.Add(id);
            }
        }

        return containers;
    }

    public static int MultiplyIds(this List<Container> containers)
    {
        var product = 1;

        foreach (var container in containers)
        {
            product *= container.Id;
        }

        return product;
    }
}
