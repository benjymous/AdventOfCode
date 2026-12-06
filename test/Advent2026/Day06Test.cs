using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestClass]
public class Day06Test
{
    readonly string input = Util.GetInput<Day06>();
    readonly string test = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";

    [TestCategory("Test")]
    [TestMethod]
    public void Corners_01Test()
    {
        Assert.AreEqual(6, Day06.Part1(test));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void LightNet_Part1_Regression()
    {
        Assert.AreEqual(513, Day06.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void LightNet_Part2_Regression()
    {
        Assert.AreEqual((45,36), Day06.Part2(input));
    }
}