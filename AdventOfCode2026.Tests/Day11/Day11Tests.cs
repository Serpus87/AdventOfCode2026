using AdventOfCode2026.Day11;

namespace AdventOfCode2026.Tests.Day11;

[TestClass]
public sealed class Day11Tests
{
    private const int DayNumber = 11;
    private const string FileName = "Example.txt";

    [TestMethod]
    public void Part1GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var input = Shared.InputReader.GetListOfStringFromFile(DayNumber, FileName);
        var expectedResult = 3545L;

        // Act
        var solution = Part1.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part2GetSolutionV2_Example_ExpectedResult()
    {
        // Arrange
        var input = Shared.InputReader.GetListOfStringFromFile(DayNumber, FileName);
        var expectedResult = 40L;

        // Act
        var solution = Part2.GetSolutionV2(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part2GetSolutionV3_Example_ExpectedResult()
    {
        // Arrange
        var input = Shared.InputReader.GetListOfStringFromFile(DayNumber, FileName);
        var expectedResult = 40L;

        // Act
        var solution = Part2.GetSolutionV3(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part2GetSolutionV4_Example_ExpectedResult()
    {
        // Arrange
        var input = Shared.InputReader.GetListOfStringFromFile(DayNumber, FileName);
        var expectedResult = 40L;

        // Act
        var solution = Part2.GetSolutionV4(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part2GetSolutionV5_Example_ExpectedResult()
    {
        // Arrange
        var input = Shared.InputReader.GetListOfStringFromFile(DayNumber, FileName);
        var expectedResult = 40L;

        // Act
        var solution = Part2.GetSolutionV5(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part2GetSolutionV6_Example_ExpectedResult()
    {
        // Arrange
        var input = Shared.InputReader.GetListOfStringFromFile(DayNumber, FileName);
        var expectedResult = 40L;

        // Act
        var solution = Part2.GetSolutionV6(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
