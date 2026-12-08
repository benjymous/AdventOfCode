using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestClass]
public class Day08Test
{
    readonly string input = Util.GetInput<Day08>();
    readonly string test = "Seed: abcde\nPassword start: 60\nPassword length: 8";

    [TestCategory("Test")]
    [DataRow(5, 'a')]
    
    [DataRow(6, 'c')]
    [DataRow(7, 'b')]

    [DataRow(8, 'e')]
    [DataRow(9, 'd')]
    [DataRow(10, 'c')]

    [DataRow(11, 'c')]
    [DataRow(12, 'a')]
    [DataRow(13, 'e')]
    [DataRow(14, 'd')]

    [DataRow(15, 'e')]
    [DataRow(16, 'b')]
    [DataRow(17, 'c')]
    [DataRow(18, 'a')]
    [DataRow(19, 'e')]

    [DataRow(20, 'c')]
    [DataRow(21, 'd')]
    [DataRow(22, 'e')]
    [DataRow(23, 'b')]
    [DataRow(24, 'c')]
    [DataRow(25, 'a')]

    [TestMethod]
    public void GetChar_01Test(int index, char expected)
    {
        var g = new Day08.Generator("abcde");

        Assert.AreEqual(expected, g.GetAt(index));
    }

    [TestMethod]
    public void Password_01Test()
    {
        Assert.AreEqual("dceacbed", Day08.Part1(test));
    }

    [TestCategory("Test")]
    [TestMethod]
    public void Password_02Test()
    {
        Assert.AreEqual("edebcaac", Day08.Part2(test));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void PasswordGenerator_Part1_Regression()
    {
        Assert.AreEqual("fhpqmsdhpqnfqmfh", Day08.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void PasswordGenerator_Part2_Regression()
    {
        Assert.AreEqual("mqnfsdqpqnfsdhpm", Day08.Part2(input));
    }
}