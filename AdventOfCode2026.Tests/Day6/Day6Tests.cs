using AdventOfCode2026.Day6;
using Shared;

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
        var input = Shared.InputReader.GetListOfStringFromFile(DayNumber, FileName);

        // Act
        var solution = Part1.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part2GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var expectedResult = "12,22";
        var input = Shared.InputReader.GetListOfStringFromFile(DayNumber, FileName);

        var requirements = new List<NodeRequirement>
        {
            new NodeRequirement(1,new Coordinate(11,20)),
            new NodeRequirement(2,new Coordinate(10,22)),
            new NodeRequirement(3,new Coordinate(12,20)),
        };
        var idOfInterest = 7;

        // Act
        var solution = Part2.GetSolution(input, requirements, idOfInterest);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
