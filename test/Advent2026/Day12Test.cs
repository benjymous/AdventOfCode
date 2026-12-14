using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestClass]
public class Day12Test
{
    readonly string input = Util.GetInput<Day12>();
    readonly string test =
@"Room ""T"":

92tt9
2929t
TTt2T
ttt29
99t9t

##.##
##..#
..#..
#...#
##.##


Room ""t"":

t9tt9
9t2tt
t9t9t
tt22t
9tt29

##.##
##..#
..#..
#..##
##.##


Room ""9"":

92229
ttt9t
t2ttt
t9t29
9tt9t

##.##
###.#
..#..
#.###
##.##


Room ""2"":

92299
222t2
222t2
9t222
29229

##.##
#..##
..#..
##..#
##.##".Replace("\r","");

    [TestCategory("Test")]
    [TestMethod]
    public void _01Test()
    {
        Assert.AreEqual(19472200, Day12.Part1(test));
    }

    [TestCategory("Test")]
    [DataRow("???", 0)]
    [TestMethod]
    public void _02Test(string input, int expected)
    {
        Assert.AreEqual(expected, Day12.Part2(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void _Part1_Regression()
    {
        Assert.AreEqual(0, Day12.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void _Part2_Regression()
    {
        Assert.AreEqual(0, Day12.Part2(input));
    }
}