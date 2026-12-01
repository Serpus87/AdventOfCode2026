using AdventOfCode2026.Day1;

namespace AdventOfCode2026.Tests.Day1
{
    [TestClass]
    public sealed class Day2Tests
    {
        [TestMethod]
        public void Part1GetSolution_Example_ExpectedResult()
        {
            // Arrange
            var expectedResult = 186276;
            var input = InputReader.GetIds("Example.txt");

            // Act
            var solution = Part1.GetSolution(input);

            // Assert
            Assert.AreEqual(expectedResult, solution);
        }

        [TestMethod]
        public void Part2GetSolution_Example_ExpectedResult()
        {
            // Arrange
            var expectedResult = 193050;
            var input = InputReader.GetIds("Example.txt");

            // Act
            var solution = Part2.GetSolution(input);

            // Assert
            Assert.AreEqual(expectedResult, solution);
        }
    }
}
