using System;
using NUnit.Framework;

public class SolutionTests
{
    [TestCase("SX.\nXX.\n..G", "Oh for crying out loud...")]
    [TestCase("SX.\nX..\nXXG", "SX.\nXP.\nXXG")]
    [TestCase(".S.\n...\n.G.", ".S.\n.P.\n.G.")]
    [TestCase("...\nS.G\n...", "...\nSPG\n...")]
    [TestCase("...\nSG.\n...", "...\nSG.\n...")]
    [TestCase(".S...\nXXX..\n.X.XX\n..X..\nG...X", ".SP..\nXXXP.\n.XPXX\n.PX..\nG...X")]
    [TestCase("S....\nXX...\n...XX\n.XXX.\nXX..G", "Oh for crying out loud...")]
    public void MatchesCodewarsSample(string map, string expected)
    {
        Assert.That(SG1.WireDHD(map), Is.EqualTo(expected));
    }

    [Test]
    public void MatchesCodewarsSampleWithTwoShortestPaths()
    {
        var map = """
            XX.S.XXX..
            XXXX.X..XX
            ...X.XX...
            XX...XXX.X
            ....XXX...
            XXXX...XXX
            X...XX...X
            X...X...XX
            XXXXXXXX.X
            G........X
            """;

        var first = """
            XX.S.XXX..
            XXXXPX..XX
            ...XPXX...
            XX.P.XXX.X
            ...PXXX...
            XXXXPP.XXX
            X...XXP..X
            X...X..PXX
            XXXXXXXXPX
            GPPPPPPP.X
            """;
        var second = first.Replace("XX.P.XXX.X", "XX..PXXX.X");

        Assert.That(SG1.WireDHD(map), Is.AnyOf(first, second));
    }

    [Test]
    public void PrefersSixShorterStepsToFiveDiagonals()
    {
        var map = """
            SX.XXX
            X.X.XX
            X.XX.X
            XX...G
            """;
        var expected = """
            SX.XXX
            XPX.XX
            XPXX.X
            XXPPPG
            """;

        Assert.That(SG1.WireDHD(map), Is.EqualTo(expected));
    }

    [TestCase("G...S", "GPPPS")]
    [TestCase("G\n.\n.\nS", "G\nP\nP\nS")]
    [TestCase("GX\nXS", "GX\nXS")]
    [TestCase("XXS\nGXX", "Oh for crying out loud...")]
    [TestCase("G..X\nXXX.\nXXXS", "GPPX\nXXXP\nXXXS")]
    public void HandlesEdgesAndNarrowMaps(string map, string expected)
    {
        Assert.That(SG1.WireDHD(map), Is.EqualTo(expected));
    }

    [Test]
    public void CrossesLargestOpenMapDiagonally()
    {
        const int size = 73;
        var row = new string('.', size);
        var rows = new string[size];
        Array.Fill(rows, row);
        rows[0] = "S" + row[1..];
        rows[^1] = row[..^1] + "G";
        var map = string.Join('\n', rows);

        for (var i = 1; i < size - 1; i++)
        {
            rows[i] = row[..i] + 'P' + row[(i + 1)..];
        }

        Assert.That(SG1.WireDHD(map), Is.EqualTo(string.Join('\n', rows)));
    }
}
