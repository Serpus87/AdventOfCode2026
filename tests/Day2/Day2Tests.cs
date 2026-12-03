using AdventOfCode2026.Day2;

namespace AdventOfCode2026.Tests.Day2;

[TestClass]
public sealed class Day2Tests
{
    [TestMethod]
    [DataRow(1, 16)]
    [DataRow(2, 11)]
    [DataRow(3, 30)]
    [DataRow(4, 35)]
    public void Part1GetSolution_Example1_ExpectedResult(int exampleNumber, int expectedResult)
    {
        // Arrange
        var input = Shared.InputReader.GetListOfCharFromFile(2, $"Example{exampleNumber}.txt");

        // Act
        var solution = Part1.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    [DataRow("rybryb", 32)]
    [DataRow("vrvbvg", 33)]
    [DataRow("groovyyoyo", 55)]
    [DataRow("roygbvroygbvroygbv", 103)]
    public void Part2GetSolution_Example_ExpectedResult(string input, int expectedResult)
    {
        // Arrange
        var temp = input.ToArray().ToList();

        // Act
        var solution = Part2.GetSolution(temp);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
