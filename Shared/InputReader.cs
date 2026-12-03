namespace Shared;

public static class InputReader
{
    public static List<int> GetListIntFromFile(int dayNumber, string fileName)
    {
        var lines = File.ReadAllLines($"Day{dayNumber}\\{fileName}");

        var integers = new List<int>();

        foreach (var line in lines)
        {
            integers.Add(int.Parse(line));
        }

        return integers;
    }

    public static string GetStringFromFile(int dayNumber, string fileName)
    {
        return File.ReadAllText($"Day{dayNumber}\\{fileName}");

        //var lines = File.ReadAllLines($"Day{dayNumber}\\{fileName}");
        //var strings = new List<string>();

        //foreach (var line in lines)
        //{
        //    strings.Add(line);
        //}

        //return strings;
    }
}
