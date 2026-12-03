using AdventOfCode2026.Day4;

namespace AdventOfCode2026.Tests.Day4;

[TestClass]
public sealed class Day4Tests
{
    private const int DayNumber = 4;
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
