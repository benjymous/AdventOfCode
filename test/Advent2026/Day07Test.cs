using AoC.Utils;
using AoC.Utils.Parser;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace AoC.Advent2026.Test;

[TestCategory("2026")]
[TestClass]
public class Day07Test
{
    readonly string input = Util.GetInput<Day07>();


    [TestCategory("Test")]
    [TestMethod]
    public void _01Test()
    {
        Assert.AreEqual((10185, 13797), Day07.Part1("A is at 10606,13707\nB is +17,-161 from A\nC is -91,+60 from D\nE is at 10379,13888\nG is +0,-0 from H\nSHOVEL is between F and C\nF is at 9960,13817\nD is between E and B"));
    }

    [TestCategory("Test")]
    [DataRow("SHOVEL", "16372,16681")]
    [DataRow("KSM", "17951,14183")]
    [DataRow("X", "!")]
    [DataRow("QPM", "!")]
    [DataRow("DNW", "!")]
    [TestMethod]
    public void _02Test(string location, string value)
    {
     
        var map = new Day07.Map(input);
        var r = map.Resolve(location);

        if (value == "!")
        {
            Assert.AreNotEqual((0, 0), r);
        }
        else
        {
            var pos = Util.ParseNumbers<int>(value).Decompose2();
            Assert.AreEqual(pos, r);
        }
    }

    [TestMethod]
    public void _02SimpleTest()
    {
        var map = new Day07.Map("A is at 0,0\nA is between SHOVEL and X\nSHOVEL is +10,+10 from X");

        Assert.AreEqual((5, 5), map.Resolve("SHOVEL"));
        Assert.AreEqual((0, 0), map.Resolve("A"));
        Assert.AreEqual((-5, -5), map.Resolve("X"));
    }

    [TestMethod]
    public void _02Partition()
    {
        var map = new Day07.Map(input);

        var keys = map.Keys();

        HashSet<string> good = [];
        HashSet<string> bad = [];

        foreach (var k in keys)
        {
            if (map.Resolve(k) != (0,0))
            {
                good.Add(k);
            }
            else
            {
                bad.Add(k);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"GOOD: {string.Join(", ", good.Order())} [{good.Count()}]");
        Console.WriteLine($"BAD: {string.Join(", ", bad.Order())} [{bad.Count()}]");
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void _Part1_Regression()
    {
        Assert.AreEqual((16372, 16681), Day07.Part1(input));
    }

    [TestCategory("Regression")]
    [TestMethod]
    public void _Part2_Regression()
    {
        Assert.AreEqual((0,0), Day07.Part2(input));
    }
}