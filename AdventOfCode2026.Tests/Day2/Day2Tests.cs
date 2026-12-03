using AdventOfCode2026.Day2;

namespace AdventOfCode2026.Tests.Day2;

[TestClass]
public sealed class Day2Tests
{
    [TestMethod]
    [DataRow(1,16)]
    [DataRow(2,11)]
    [DataRow(3,30)]
    [DataRow(4,35)]
    public void Part1GetSolution_Example1_ExpectedResult(int exampleNumber, int expectedResult)
    {
        // Arrange
        var input = Shared.InputReader.GetStringFromFile(2, $"Example{exampleNumber}.txt");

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

        // Act
        var solution = Part2.GetSolution();

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
