using AdventOfCode2026.Day10;

namespace AdventOfCode2026.Tests.Day10;

[TestClass]
public sealed class Day10Tests
{
    private const int DayNumber = 10;
    private const string FileName = "Example.txt";

    [TestMethod]
    [DataRow(1, 28)]
    [DataRow(2, 36)]
    [DataRow(3, 48)]
    public void Part1GetSolution_Example_ExpectedResult(int exampleNumber, int expectedResult)
    {
        // Arrange
        var input = Shared.InputReader.GetListOfStringFromFile($"Day{DayNumber}\\Examples\\Example{exampleNumber}.txt");

        // Act
        var solution = Part1.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part1GetSolution_FullExample_ExpectedResult()
    {
        // Arrange
        var input = Shared.InputReader.GetListOfStringFromFile($"Day{DayNumber}\\Examples\\Example4.txt");
        var expectedResult = 48384;

        // Act
        var solution = Part1.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part2GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var input = Shared.InputReader.GetListOfStringFromFile($"Day{DayNumber}\\Examples\\Example4.txt");
        var expectedResult = 0;

        // Act
        var solution = Part2.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
