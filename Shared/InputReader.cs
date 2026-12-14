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

    public static List<string> GetListOfStringFromFile(int dayNumber, string fileName)
    {
        var path = $"Day{dayNumber}\\{fileName}";
        return GetListOfStringFromFile(path);
    }

    public static List<string> GetListOfStringFromFile(string path)
    {
        var lines = File.ReadAllLines(path);

        var strings = new List<string>();

        foreach (var line in lines)
        {
            strings.Add(line);
        }

        return strings;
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

    public static List<string> GetListOfStringFromLineInFile(int dayNumber, string fileName)
    {
        var text = File.ReadAllText($"Day{dayNumber}\\{fileName}");
        var strings = new List<string>();
        var subString = string.Empty;

        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == ' ')
            {
                strings.Add(subString);
                subString = string.Empty;
                continue;
            }

            subString += text[i];
        }

        strings.Add(subString);

        return strings;
    }

    public static char[,] GetCharStructFromFile(string path)
    {
        var lines = File.ReadAllLines(path);

        var numberOfRows = lines.Length;
        var numberOfColumns = lines[0].Length;

        var charStruct = new char[numberOfRows, numberOfColumns];

        for (int row = 0; row < numberOfRows; row++)
        {
            for (int column = 0; column < numberOfColumns; column++)
            {
                charStruct[row, column] = lines[row][column]; 
            }
        }

        return charStruct;
    }
}
