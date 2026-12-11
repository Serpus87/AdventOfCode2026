using AdventOfCode2026.Day5;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace AdventOfCode2026.Tests.Day5;

[TestClass]
public sealed class OctalServiceTests
{
    [TestMethod]
    [DataRow("123","173")]
    [DataRow("173","255")]
    [DataRow("125","175")]
    [DataRow("900","1604")]
    [DataRow("81","121")]
    [DataRow("9","11")]
    [DataRow("99","143")]
    public void OctalReplace_Input_ExpectedResult(string input, string expectedResult)
    {
        // Arrange

        // Act
        var result = OctalService.OctalReplace(input);

        // Assert
        Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    [DataRow("4096", "10000")]
    public void OctalReplace_SpecificInput_ExpectedResult(string input, string expectedResult)
    {
        // Arrange

        // Act
        var result = OctalService.OctalReplace(input);

        // Assert
        Assert.AreEqual(expectedResult, result);
    }
}
