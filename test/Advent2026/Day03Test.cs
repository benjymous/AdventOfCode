using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestClass]
public class Day03Test
{
    readonly string input = Util.GetInput<Day03>();

    [TestCategory("Test")]
    [DataRow("#...#\n.....\n.....\n.....\n#...#", 1)]
    [DataRow(".#..#\n.....\n.....\n.#..#\n.....", 1)]
    [DataRow(".....\n.....\n.##..\n.##..\n.....", 1)]
    [DataRow("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 1)]
    [DataRow("#..#\n.##.\n.##.\n#..#", 2)]
    [DataRow("#...#\n.....\n..#.#\n.....\n#.#.#", 2)]
    [DataRow("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", 2)]
    [DataRow(".##..\n.##.#\n.....\n#.##.\n..##.", 2)]
    [DataRow("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)]
    [DataRow("#####\n#####\n#####\n#####\n#####", 30)]
    [TestMethod]
    public void TreeSquares_01Test(string input, int expected)
    {
        Assert.AreEqual(expected, Day03.Part1(input));
    }

    [TestCategory("Test")]
    [DataRow("#...#\n.....\n.....\n.....\n#...#", 1)]
    [DataRow(".#...\n....#\n.....\n#....\n...#.", 1)]
    [DataRow("..#..\n.....\n#...#\n.....\n..#..", 1)]
    [DataRow("....#..\n.......\n#......\n.......\n......#\n.......\n..#....", 1)]
    [DataRow("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 6)]
    [DataRow("..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..", 6)]
    [DataRow("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 5)]
    [DataRow("#######\n#######\n#######\n#######\n#######\n#######\n#######", 196)]
    [TestMethod]
    public void TreeSquares_02Test(string input, int expected)
    {
        Assert.AreEqual(expected, Day03.Part2(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void Forest_Part1_Regression()
    {
        Assert.AreEqual(380, Day03.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void Forest_Part2_Regression()
    {
        Assert.AreEqual(1980, Day03.Part2(input));
    }
}