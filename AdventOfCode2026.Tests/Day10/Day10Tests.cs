using AdventOfCode2026.Day10;

namespace AdventOfCode2026.Tests.Day10;

[TestClass]
public sealed class Day10Tests
{
    private const int DayNumber = 10;
    private const string FileName = "Example.txt";

    [TestMethod]
    public void Part1GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var expectedResult = 0;

        // Act
        var solution = Part1.GetSolution();

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part2GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var expectedResult = 0;

        // Act
        var solution = Part2.GetSolution();

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
