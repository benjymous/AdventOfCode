using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestClass]
public class Day09Test
{
    readonly string input = Util.GetInput<Day09>();

    [TestCategory("Test")]
    [DataRow("...#..\n......\nF...F.\nL..7..\n......\n...#..", 290521)]
    [DataRow("F-7\n|#|\nL-J", 50104)]
    [DataRow("...\n.#.\n...", 50104)]
    [DataRow("..........\n.|.F..|...\n..|....-..\n...L.F-..J\nL...#...-.\n.....-...|\n..7#L..|..\n|.........\n..||..-.-.\n..........", 1853455)]
    [TestMethod]
    public void CircuitRepair_01Test(string input, int expected)
    {
        Assert.AreEqual(expected, Day09.Part1(input));
    }

    [TestCategory("Test")]
    [DataRow("...#..\n......\nF...F.\nL..7..\n......\n...#..", 662985)]
    [DataRow("F-7\n|#|\nL-J", 50104)]
    [DataRow("...\n.#.\n...", 50104)]
    [DataRow("..........\n.|.F..|...\n..|....-..\n...L.F-..J\nL...#...-.\n.....-...|\n..7#L..|..\n|.........\n..||..-.-.\n..........", 2663193)]
    [TestMethod]
    public void CircuitRepair_02Test(string input, int expected)
    {
        Assert.AreEqual(expected, Day09.Part2(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void _Part1_Regression()
    {
        Assert.AreEqual(7948364570, Day09.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void _Part2_Regression()
    {
        Assert.AreEqual(8651487363, Day09.Part2(input));
    }
}