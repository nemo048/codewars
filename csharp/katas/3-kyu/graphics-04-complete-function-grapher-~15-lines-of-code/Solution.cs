using System;
using Microsoft.CodeAnalysis.CSharp.Scripting;

namespace smile67Kata;

public class Kata
{
    public void functionGrapher(string expression)
    {
        var function = CSharpScript.EvaluateAsync<Func<double, double>>($"using System; x => {expression}")
            .GetAwaiter().GetResult();

        for (var x = -50.0; x <= 50; x += 0.25)
        {
            Plot(x, function(x));
        }
    }

    private static void Plot(double x, double y)
    {
        var column = Math.Truncate(50 + x);
        var row = Math.Truncate(25 - y);

        if (column is >= 0 and < 100 && row is >= 0 and < 50)
        {
            Drawing.Canvas[(int)column, (int)row] = true;
        }
    }
}
