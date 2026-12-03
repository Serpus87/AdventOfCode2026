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
    }

    public static List<char> GetListOfCharFromFile(int dayNumber, string fileName)
    {
        var text = File.ReadAllText($"Day{dayNumber}\\{fileName}");
        var chars = new List<char>();

        for (int i = 0; i < text.Length; i++)
        {
            chars.Add(text[i]);
        }

        return chars;
    }
}
