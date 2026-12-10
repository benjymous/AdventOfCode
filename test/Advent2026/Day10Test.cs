using AoC.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestClass]
public class Day10Test
{
    readonly string input = Util.GetInput<Day10>();

    readonly string test = 
@"###################
#@#...#@....#@....#
#.#.#.#.###.#.#####
#...#.#.#.#.#.#...#
#.#####.#.#.#.#.#.#
#....S#...#S#...#S#
###################

#########################
#@..#.#@....#@..#.#@....#
#.###.#.#####.#.#.#####.#
#.....#.#...#.#.#.#.#...#
#####.#.#.###.###.#.#.###
#....S#....S#....S#....S#
#########################

#########################
#@..#...#@....#.#@......#
#.#.#.#.#.#####.#.#.#####
#.#...#.#.#.....#.#.....#
#.#######.#.###.#.#####.#
#...#...#.#...#.#.#...#.#
#.#.#.###.###.#.#.###.#.#
#.#....S#.....#S#...#..S#
#########################".Replace("\r","");

    [TestCategory("Test")]
    [TestMethod]
    public void _01Test()
    {
        Assert.AreEqual(48384, Day10.Part1(test));
    }

    [TestCategory("Test")]
    [TestMethod]
    public void _02Test()
    {
        Assert.AreEqual(11424, Day10.Part2(test));
    }

    [TestCategory("Test")]
    [DataRow(0, 33)]
    //[DataRow(1, 0)]
    [DataRow(2, 34)]
    [DataRow(3, 72)]
    [DataRow(4, 533)]
    [TestMethod]
    public void IndividualReal_02Test(int index, int expected)
    {
        var sections = input.SplitSections();//.Select(r => new Day10.Map(r)).ToArray();
        var res = new Day10.Map(sections[index]).BroadcastMode(index);

        Assert.AreEqual(expected, res);
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void _Part1_Regression()
    {
        Assert.AreEqual(45408190464, Day10.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void _Part2_Regression()
    {
        Assert.AreEqual(0, Day10.Part2(input));
    }
}