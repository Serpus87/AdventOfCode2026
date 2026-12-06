using AdventOfCode2026.Day5;

namespace AdventOfCode2026.Tests.Day5;

[TestClass]
public sealed class Day5Tests
{
    private const int DayNumber = 5;
    private const string FileName = "Example.txt";

    [TestMethod]
    public void Part1GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var expectedResult = 4268;
        var input = Shared.InputReader.GetListOfStringFromLineInFile(DayNumber, FileName);

        // Act
        var solution = Part1.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part2GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var expectedResult = 35332647;
        var input = Shared.InputReader.GetListOfStringFromLineInFile(DayNumber, FileName);

        // Act
        var solution = Part2.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
