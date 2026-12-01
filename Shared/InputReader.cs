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
}
