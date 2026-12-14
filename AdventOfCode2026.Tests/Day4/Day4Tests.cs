using AdventOfCode2026.Day4;

namespace AdventOfCode2026.Tests.Day4;

[TestClass]
public sealed class Day4Tests
{
    private const int DayNumber = 4;
    private const string FileName = "Example.txt";

    [TestMethod]
    [DataRow(0, 3)]
    [DataRow(1, 2)]
    [DataRow(2, 5)]
    [DataRow(3, 4)]
    [DataRow(4, 1)]
    [DataRow(5, 1)]
    public void Part1GetSolution_ExamplePerLine_ExpectedResult(int lineNumber, int expectedResult)
    {
        // Arrange
        var fullExampleInput = Shared.InputReader.GetListOfStringFromFile(DayNumber, FileName);
        var testInput = new List<string> { fullExampleInput[lineNumber] };

        // Act
        var solution = Part1.GetSolution(testInput);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }

    [TestMethod]
    public void Part1GetSolution_Example_ExpectedResult()
    {
        // Arrange
        var expectedResult = 16;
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
        var expectedResult = 16;
        var input = Shared.InputReader.GetListOfStringFromFile(DayNumber, "Example2.txt");

        // Act
        var solution = Part2.GetSolution(input);

        // Assert
        Assert.AreEqual(expectedResult, solution);
    }
}
