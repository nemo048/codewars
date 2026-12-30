using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

public class PrefixDiff
{
    public string Diff(string expr)
    {
        var tokens = expr.Split(['(', ')', ' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        var terms = new Stack<Term>();

        for (var i = tokens.Length - 1; i >= 0; i--)
        {
            var token = tokens[i];
            var term = token switch
            {
                "x" => new Term(new Expression("x"), 1),
                "sin" or "cos" or "tan" or "exp" or "ln" => ApplyFunction(token, terms.Pop()),
                "+" or "-" or "*" or "/" or "^" => ApplyOperator(token, terms.Pop(), terms.Pop()),
                _ => new Term(new Number(double.Parse(token, CultureInfo.InvariantCulture)), 0)
            };
            terms.Push(term);
        }

        return Format(terms.Pop().Derivative);
    }

    private sealed record Term(Expression Value, Expression Derivative);

    private static Term ApplyFunction(string name, Term argument)
    {
        var (u, du) = argument;
        var value = new Call(name, u);
        var derivative = name switch
        {
            "sin" => du * new Call("cos", u),
            "cos" => du * (-1 * new Call("sin", u)),
            "tan" => du / Power(new Call("cos", u), 2),
            "exp" => du * value,
            "ln" => du / u,
            _ => throw new ArgumentOutOfRangeException(nameof(name))
        };

        return new Term(value, derivative);
    }

    private static Term ApplyOperator(string op, Term left, Term right)
    {
        var (u, du) = left;
        var (v, dv) = right;

        return op switch
        {
            "+" => new Term(u + v, du + dv),
            "-" => new Term(u - v, du - dv),
            "*" => new Term(u * v, du * v + u * dv),
            "/" when dv is Number(0) => new Term(u / v, du / v),
            "/" => new Term(u / v, (du * v - u * dv) / Power(v, 2)),
            "^" => ApplyPower(left, right),
            _ => throw new ArgumentOutOfRangeException(nameof(op))
        };
    }

    private static Term ApplyPower(Term basis, Term exponent)
    {
        var (u, du) = basis;
        var (v, dv) = exponent;
        var value = Power(u, v);
        if (value is Number)
        {
            return new Term(value, 0);
        }

        if (dv is Number(0))
        {
            return new Term(value, du * (v * Power(u, v - 1)));
        }

        var logarithmicDerivative = dv * new Call("ln", u) + v * (du / u);

        return new Term(value, value * logarithmicDerivative);
    }

    private static Expression Power(Expression basis, Expression exponent)
    {
        return (basis, exponent) switch
        {
            (_, Number(0)) or (Number(1), _) => 1,
            (_, Number(1)) => basis,
            (Number(var a), Number(var b)) => new Number(Math.Pow(a, b)),
            _ => new Call("^", basis, exponent)
        };
    }

    private sealed record Number(double Value) : Expression(Value.ToString(CultureInfo.InvariantCulture));

    private sealed record Call(string Name, params Expression[] Arguments) : Expression(Name);

    private record Expression(string Text)
    {
        public static implicit operator Expression(int value) => new Number(value);

        public static Expression operator +(Expression left, Expression right)
        {
            return (left, right) switch
            {
                (Number(0), _) => right,
                (_, Number(0)) => left,
                (Number(var a), Number(var b)) => new Number(a + b),
                _ => new Call("+", left, right)
            };
        }

        public static Expression operator -(Expression left, Expression right)
        {
            return (left, right) switch
            {
                (_, Number(0)) => left,
                (Number(var a), Number(var b)) => new Number(a - b),
                (Number(0), _) => -1 * right,
                _ => new Call("-", left, right)
            };
        }

        public static Expression operator *(Expression left, Expression right)
        {
            return (left, right) switch
            {
                (Number(0), _) or (_, Number(0)) => 0,
                (Number(1), _) => right,
                (_, Number(1)) => left,
                (Number(var a), Number(var b)) => new Number(a * b),
                _ => new Call("*", left, right)
            };
        }

        public static Expression operator /(Expression left, Expression right)
        {
            return (left, right) switch
            {
                (Number(0), _) => 0,
                (_, Number(1)) => left,
                (Number(var a), Number(var b)) => new Number(a / b),
                _ => new Call("/", left, right)
            };
        }
    }

    private static string Format(Expression expression)
    {
        var result = new StringBuilder();
        var pending = new Stack<Expression>();
        pending.Push(expression);

        while (pending.TryPop(out var current))
        {
            Append(current, result, pending);
        }

        return result.ToString();
    }

    private static void Append(Expression expression, StringBuilder result, Stack<Expression> pending)
    {
        if (expression is not Call call)
        {
            result.Append(expression.Text);

            return;
        }

        result.Append('(').Append(call.Name);
        pending.Push(new Expression(")"));
        for (var i = call.Arguments.Length - 1; i >= 0; i--)
        {
            pending.Push(call.Arguments[i]);
            pending.Push(new Expression(" "));
        }
    }
}
