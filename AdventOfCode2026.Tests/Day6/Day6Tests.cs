using AdventOfCode2026.Day6;

namespace AdventOfCode2026.Tests.Day6;

[TestClass]
public sealed class Day6Tests
{
    private const int DayNumber = 6;
    private const string FileName = "Example.txt";

    [TestMethod]
    public void Part1GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var expectedResult = 6;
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
        var expectedResult = 0;
        var input = Shared.InputReader.GetListStringFromFile(DayNumber, FileName);

        // Act
        var solution = Part2.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
