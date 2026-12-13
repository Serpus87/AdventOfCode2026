using AdventOfCode2026.Day9;

namespace AdventOfCode2026.Tests.Day9;

[TestClass]
public sealed class Day9Tests
{
    private const int DayNumber = 9;
    private const string FileName = "Example.txt";

    [TestMethod]
    [DataRow(1, 290521ul)]
    [DataRow(2, 50104ul)]
    [DataRow(3, 50104ul)]
    [DataRow(4, 1853455ul)]
    public void Part1GetSolution_Example_ExpectedResult(int exampleNumber, ulong expectedResult)
    {
        // Arrange
        var input = Shared.InputReader.GetCharStructFromFile($"Day{DayNumber}\\Examples\\Example{exampleNumber}.txt");

        // Act
        var solution = Part1.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    [DataRow(1, 290521ul)]
    [DataRow(2, 50104ul)]
    [DataRow(3, 50104ul)]
    [DataRow(4, 1853455ul)]
    public void Part2GetSolution_Example_ExpectedResult(int exampleNumber, ulong expectedResult)
    {
        // Arrange
        var input = Shared.InputReader.GetCharStructFromFile($"Day{DayNumber}\\Examples\\Example{exampleNumber}.txt");

        // Act
        var solution = Part2.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
