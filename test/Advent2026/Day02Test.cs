using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestClass]
public class Day02Test
{
    readonly string input = Util.GetInput<Day02>();

    [TestCategory("Test")]
    [DataRow("obbvb", 16)]
    [DataRow("roygbv", 11)]
    [DataRow("vbgyor", 30)]
    [DataRow("vvvvvv", 35)]
    [TestMethod]
    public void RainbowRoad_01Test(string input, int expected)
    {
        Assert.AreEqual(expected, Day02.Part1(input));
    }

    [TestCategory("Test")]
    [DataRow("rybryb", 32)]
    [DataRow("vrvbvg", 33)]
    [DataRow("groovyyoyo", 55)]
    [DataRow("roygbvroygbvroygbv", 103)]
    [TestMethod]
    public void RainbowRoad_02Test(string input, int expected)
    {
        Assert.AreEqual(expected, Day02.Part2(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void Farmbot_Part1_Regression()
    {
        Assert.AreEqual(3577, Day02.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void Farmbot_Part2_Regression()
    {
        Assert.AreEqual(5947, Day02.Part2(input));
    }
}