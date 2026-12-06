using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using AdventOfCode2026.Day5;

namespace AdventOfCode2026.Tests.Day5;

[TestClass]
public sealed class ButtonTests
{
    [TestMethod]
    [DataRow("1", "9")]
    [DataRow("2", "2")]
    [DataRow("11", "99")]
    [DataRow("21", "29")]
    [DataRow("111", "999")]
    [DataRow("121", "929")]
    [DataRow("0", "0")]
    [DataRow("9", "9")]
    public void ApplyOperatorReplace_Input_ExpectedResult(string startDisplay, string expectedResult)
    {
        // Arrange
        var button = new Button("[1->9]", 0);

        // Act
        var result = button.ApplyOperator(startDisplay);

        // Assert
        Assert.AreEqual(expectedResult, result);
    }
}
