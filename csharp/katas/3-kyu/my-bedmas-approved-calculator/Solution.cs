using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

public static class Kata
{
    public static double Calculate(string s)
    {
        var values = new Stack<double>();
        var operators = new Stack<string>();

        foreach (var token in Tokenize(s))
        {
            ProcessToken(token, values, operators);
        }

        Reduce(values, operators);

        return values.Pop();
    }

    private static IEnumerable<string> Tokenize(string expression)
    {
        const string pattern = @"[0-9.]+(?:[eE][+-]?[0-9]+)?|\S";
        var needsOperand = true;

        foreach (Match match in Regex.Matches(expression, pattern))
        {
            var token = match.Value;

            yield return token switch
            {
                "-" when needsOperand => "negate",
                "+" when needsOperand => "positive",
                _ => token
            };

            needsOperand = token is "(" or "+" or "-" or "*" or "/" or "^";
        }
    }

    private static void ProcessToken(string token, Stack<double> values, Stack<string> operators)
    {
        switch (token)
        {
            case ")":
                Reduce(values, operators);
                operators.Pop();
                break;
            case "+" or "-" or "*" or "/":
                Reduce(values, operators, Precedence(token));
                operators.Push(token);
                break;
            case "(" or "^" or "negate":
                operators.Push(token);
                break;
            case "positive":
                break;
            default:
                values.Push(double.Parse(token, CultureInfo.InvariantCulture));
                break;
        }
    }

    private static int Precedence(string operation) => operation switch
    {
        "(" => 0,
        "+" or "-" => 1,
        "*" or "/" => 2,
        "negate" => 3,
        "^" => 4,
        _ => throw new FormatException()
    };

    private static void Reduce(Stack<double> values, Stack<string> operators, int minimumPrecedence = 1)
    {
        while (operators.TryPeek(out var operation) && Precedence(operation) >= minimumPrecedence)
        {
            operators.Pop();
            var right = values.Pop();
            var result = operation switch
            {
                "+" => values.Pop() + right,
                "-" => values.Pop() - right,
                "*" => values.Pop() * right,
                "/" => values.Pop() / right,
                "^" => Math.Pow(values.Pop(), right),
                "negate" => -right,
                _ => throw new FormatException()
            };

            values.Push(result);
        }
    }
}
