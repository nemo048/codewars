using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace smile67Kata;

internal static class Drawing
{
    public static bool[,] Canvas { get; } = new bool[100, 50];
}

public class SolutionTests
{
    [SetUp]
    public void ClearCanvas()
    {
        Array.Clear(Drawing.Canvas);
    }

    private static IEnumerable<TestCaseData> Samples()
    {
        yield return Sample("Math.Sin(x*0.2)*23", x => Math.Sin(x * 0.2) * 23);
        yield return Sample("Math.Pow(x,2)*0.05-15", x => x * x * 0.05 - 15);
        yield return Sample("Math.Pow(x,3)*0.001", x => x * x * x * 0.001);
        yield return Sample("Math.Tan(x*0.05)*2", x => Math.Tan(x * 0.05) * 2);
        yield return Sample("0.3*Math.Pow(x,2)-Math.Pow(x,3)*0.03+x*0.2+2",
            x => 0.3 * (x * x) - x * x * x * 0.03 + x * 0.2 + 2);
        yield return Sample("Math.Sin(x*0.1)*23", x => Math.Sin(x * 0.1) * 23);
        yield return Sample("x*x*0.05-15", x => x * x * 0.05 - 15);
    }

    private static TestCaseData Sample(string expression, Func<double, double> function)
    {
        return new TestCaseData(expression, function).SetName($"MatchesCodewarsSample({expression})");
    }

    [TestCaseSource(nameof(Samples))]
    public void MatchesCodewarsSample(string expression, Func<double, double> function)
    {
        new Kata().functionGrapher(expression);

        var expected = from column in Enumerable.Range(0, 100)
                       from offset in new[] { 0, 0.25, 0.5, 0.75 }
                       let row = (int)(25 - function(column - 50 + offset))
                       where row is >= 0 and < 50
                       select (column, row);

        Assert.That(Pixels(), Is.EquivalentTo(expected.Distinct()));
    }

    [Test]
    public void ReachesBothCornersWithoutWritingPastTheRightEdge()
    {
        new Kata().functionGrapher("-x / 2");

        var diagonal = Enumerable.Range(0, 100).Select(column => (column, column / 2));
        Assert.That(Pixels(), Is.EquivalentTo(diagonal));
    }

    [Test]
    public void SamplesFourPointsPerColumnWithoutJoiningThem()
    {
        new Kata().functionGrapher("8 * x");

        var rows = Pixels().Where(pixel => pixel.Column == 50).Select(pixel => pixel.Row);
        Assert.That(rows, Is.EquivalentTo(new[] { 25, 23, 21, 19 }));
    }

    [Test]
    public void TruncatesFractionalRowsBeforeClipping()
    {
        new Kata().functionGrapher("25.25");

        var topEdge = Enumerable.Range(0, 100).Select(column => (column, 0));
        Assert.That(Pixels(), Is.EquivalentTo(topEdge));
    }

    [TestCase("26")]
    [TestCase("-25")]
    [TestCase("Math.Sqrt(-1)")]
    [TestCase("1.0 / 0.0")]
    public void SkipsInvisibleValues(string expression)
    {
        new Kata().functionGrapher(expression);

        Assert.That(Pixels(), Is.Empty);
    }

    [Test]
    public void PreservesExistingPixels()
    {
        Drawing.Canvas[0, 0] = true;

        new Kata().functionGrapher("0");

        Assert.That(Drawing.Canvas[0, 0], Is.True);
    }

    private static IEnumerable<(int Column, int Row)> Pixels()
    {
        return from column in Enumerable.Range(0, 100)
               from row in Enumerable.Range(0, 50)
               where Drawing.Canvas[column, row]
               select (column, row);
    }
}
