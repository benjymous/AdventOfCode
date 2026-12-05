using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestClass]
public class Day05Test
{
    readonly string input = Util.GetInput<Day05>();

    [TestCategory("Test")]
    [TestMethod]
    public void Buttons_01Test()
    {
        Assert.AreEqual(4268, Day05.Part1("[9] [*9] [/2] [1->9] [oct] [bksp]"));
    }

    [TestCategory("Test")]
    [TestMethod]
    public void Buttons_02Test()
    {
        Assert.AreEqual(35332647, Day05.Part2("[9] [*9] [/2] [1->9] [oct] [bksp]"));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void Microwave_Part1_Regression()
    {
        Assert.AreEqual(17925, Day05.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void Microwave_Part2_Regression()
    {
        Assert.AreEqual(41404222, Day05.Part2(input));
    }
}