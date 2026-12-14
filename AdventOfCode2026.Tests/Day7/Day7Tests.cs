using AdventOfCode2026.Day7;
using Shared;

namespace AdventOfCode2026.Tests.Day7;

[TestClass]
public sealed class Day7Tests
{
    private const int DayNumber = 7;
    private const string FileName = "Example.txt";

    [TestMethod]
    public void Part1GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var expectedResult = "10185,13797";
        var input = InputReader.GetListOfStringFromFile(DayNumber, FileName);

        // Act
        var solution = Part1.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    //[TestMethod]
    //public void Part2GetSolution_Example_ExpectedResult()
    //{
    //    // Arrange
    //    var expectedResult = 0;

    //    // Act
    //    var solution = Part2.GetSolution();

    //    // Assert
    //    Assert.AreEqual(expectedResult, solution);
    //}
}
