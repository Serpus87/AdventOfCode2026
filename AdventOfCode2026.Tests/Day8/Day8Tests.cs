using AdventOfCode2026.Day8;

namespace AdventOfCode2026.Tests.Day8;

[TestClass]
public sealed class Day8Tests
{
    private const int DayNumber = 8;
    private const string FileName = "Example.txt";

    [TestMethod]
    public void Part1GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var expectedResult = "dceacbed";
        var input = Shared.InputReader.GetListStringFromFile(DayNumber, FileName);

        // Act
        var solution = Part1.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part2GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var expectedResult = string.Empty;
        var input = Shared.InputReader.GetListStringFromFile(DayNumber, FileName);

        // Act
        var solution = Part2.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
