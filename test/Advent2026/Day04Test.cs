using AoC.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections;
using System.Linq;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestClass]
public class Day04Test
{
    readonly string input = Util.GetInput<Day04>();

    [TestCategory("Test")]
    [DataRow("rgbrgbrgbr", 3)]
    [DataRow("?rv", 2)]
    [DataRow("rgrg", 2)]
    [DataRow("r?rg", 2)]
    [DataRow("r??g", 2)]
    [DataRow("o??v???y", 5)]
    [DataRow("??bg?v??", 4)]
    [DataRow("??b?????", 1)]
    [DataRow("???", 1)]

    [DataRow("gv??rr", 6)] // ?

     
    [DataRow("????r?o?", 3)]
    [DataRow("o???b?g", 5)]
    [DataRow("??oyo??v", 6)]
    [DataRow("??b?g", 3)]
    [DataRow("??v?gg??", 4)]

    [DataRow("yrrorrrrrrrrrrrrrrrrrrrrrrrrrrrrr?", 33)]
    [DataRow("roygbv", 6)]

    [TestMethod]
    public void PatternGeneration01Test(string input, int expected)
    {
        Assert.AreEqual(expected, Day04.SolvePattern(input));
    }

    [TestCategory("Test")]
    [DataRow("rgbrgbrgbr", "rgb")]
    [DataRow("?rv", "vrv")]
    [DataRow("o??v???y", "ovyvo")]
    [DataRow("??bg?v??", "bvbg")]
    [DataRow("??b?????", "b")]
    [DataRow("???", "r")]
    [TestMethod]
    public void PatternVerification01Test(string input, string pattern)
    {
        Assert.IsTrue(Day04.TestPattern(input, pattern.ToArray()));
    }

    [TestCategory("Test")]
    [DataRow("rgb,???", "rgb")]
    [DataRow("???,rgb", "rgb")]
    [DataRow("?g?,r?b", "rgb")]
    [DataRow("?r,v", "vr")]
    [TestMethod]
    public void PatternMerge01Test(string input, string expected)
    {
        var parts = input.Split(",").Select(v => v.ToArray()).ToArray();
        Assert.AreEqual(expected, Day04.MergeParts(parts).AsString());
    }

    [TestCategory("Test")]
    [TestMethod]
    public void PrintRun01Test()
    {
        Assert.AreEqual(16, Day04.Part1("rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???\n"));
    }

    [TestCategory("Test")]
    [TestMethod]
    public void PrintRun02Test()
    {
        Assert.AreEqual(16, Day04.Part2("rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r\n"));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void CodePrinter_Part1_Regression()
    {
        Assert.AreEqual(7993, Day04.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void CodePrinter_Part2_Regression()
    {
        Assert.AreEqual(1709, Day04.Part2(input));
    }
}