using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestCategory("Z3")]
[TestClass]
public class Day07Test
{
    readonly string input = Util.GetInput<Day07>();

    [TestCategory("Test")]
    [TestMethod]
    public void _01Test()
    {
        var m = Day07.Model.Create("A is at 10606,13707\nB is +17,-161 from A\nC is -91,+60 from D\nE is at 10379,13888\nG is +0,-0 from H\nSHOVEL is between F and C\nF is at 9960,13817\nD is between E and B");

        Assert.AreEqual("10185,13797", m.Resolve("SHOVEL"));
    }

    [TestMethod]
    public void _02SimpleTest()
    {
        var m = Day07.Model.Create("A is at 0,0\nA is between SHOVEL and X\nSHOVEL is +10,+10 from X");

        Assert.AreEqual("5,5", m.Resolve("SHOVEL"));
        Assert.AreEqual("0,0", m.Resolve("A"));
        Assert.AreEqual("-5,-5", m.Resolve("X"));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void _Part1_Regression()
    {
        Assert.AreEqual("16372,16681", Day07.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void _Part2_Regression()
    {
        Assert.AreEqual("17808,14704", Day07.Part2(input));
    }
}