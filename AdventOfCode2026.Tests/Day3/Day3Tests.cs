using AdventOfCode2026.Day3;

namespace AdventOfCode2026.Tests.Day3;

[TestClass]
public sealed class Day3Tests
{
    private const int DayNumber = 3;
    private const string FileName = "Example.txt";

    [TestMethod]
    [DataRow(1,1)]
    [DataRow(2,1)]
    [DataRow(3,1)]
    [DataRow(4,1)]
    [DataRow(5,2)]
    [DataRow(6,2)]
    [DataRow(7,2)]
    [DataRow(8,2)]
    [DataRow(9,5)]
    [DataRow(10,30)]
    public void Part1GetSolution_Example_ExpectedResult(int exampleNumber, int expectedResult)
    {
        // Arrange
        var input = Shared.InputReader.GetCharStructFromFile($"Day{DayNumber}\\Examples\\Part1\\Example{exampleNumber}.txt");

        // Act
        var solution = Part1.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    [DataRow(1, 1)]
    [DataRow(2, 1)]
    [DataRow(3, 1)]
    [DataRow(4, 1)]
    [DataRow(5, 6)]
    [DataRow(6, 6)]
    [DataRow(7, 5)]
    [DataRow(8, 196)]
    public void Part2GetSolution_Example_ExpectedResult(int exampleNumber, int expectedResult)
    {
        // Arrange
        var input = Shared.InputReader.GetCharStructFromFile($"Day{DayNumber}\\Examples\\Part2\\Example{exampleNumber}.txt");

        // Act
        var solution = Part2.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
