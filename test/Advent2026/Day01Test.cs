using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestClass]
public class Day01Test
{
    readonly string input = Util.GetInput<Day01>();
    readonly string test = "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76";

    [TestCategory("Test")]
    [TestMethod]
    public void ContainerSorting_01Test()
    {
        Assert.AreEqual(186276, Day01.Part1(test));
    }

    [TestCategory("Test")]
    [TestMethod]
    public void ContainerSorting_02Test()
    {
        Assert.AreEqual(193050, Day01.Part2(test));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void DustyShed_Part1_Regression()
    {
        Assert.AreEqual(687028804, Day01.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void DustyShed_Part2_Regression()
    {
        Assert.AreEqual(312967830, Day01.Part2(input));
    }
}