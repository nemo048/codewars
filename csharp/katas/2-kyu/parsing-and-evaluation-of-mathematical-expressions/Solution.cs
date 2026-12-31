using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Evaluation
{
    public class Evaluate
    {
        public string eval(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                return "ERROR";
            }

            try
            {
                var result = new Calculator().Calculate(expression);

                return result.ToString(CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                return "ERROR";
            }
        }

        private sealed class Calculator
        {
            private Stack<double> Values { get; } = new();
            private Stack<string> Operators { get; } = new();
            private bool NeedsOperand { get; set; } = true;

            public double Calculate(string expression)
            {
                const string number = @"(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)(?:[eE][+-]?[0-9]+)?";
                const string function = @"[A-Za-z]+(?:\s*\()?";

                foreach (Match match in Regex.Matches(expression, number + "|" + function + @"|\S"))
                {
                    ReadToken(match.Value);
                }

                if (NeedsOperand)
                {
                    throw new FormatException();
                }

                Reduce();
                if (Operators.Count != 0)
                {
                    throw new FormatException();
                }

                return Values.Pop();
            }

            private void ReadToken(string token)
            {
                if (NeedsOperand)
                {
                    ReadOperand(token);

                    return;
                }

                if (token == ")")
                {
                    CloseGroup();

                    return;
                }

                if (token is not ("+" or "-" or "*" or "/" or "&"))
                {
                    throw new FormatException();
                }

                if (token != "&")
                {
                    Reduce(Precedence(token));
                }

                Operators.Push(token);
                NeedsOperand = true;
            }

            private void ReadOperand(string token)
            {
                if (token == "-")
                {
                    Operators.Push("negate");

                    return;
                }

                if (token.EndsWith('('))
                {
                    Operators.Push(token);

                    return;
                }

                PushValue(Convert.ToDouble(token, CultureInfo.InvariantCulture));
                NeedsOperand = false;
            }

            private void CloseGroup()
            {
                Reduce();
                if (!Operators.TryPop(out var opening))
                {
                    throw new FormatException();
                }

                if (opening != "(")
                {
                    var name = opening[..^1].TrimEnd().ToLowerInvariant();
                    PushValue(ApplyFunction(name, Values.Pop()));
                }
            }

            private static int Precedence(string operation) => operation switch
            {
                "+" or "-" => 1,
                "*" or "/" => 2,
                "negate" => 3,
                "&" => 4,
                _ => 0
            };

            private void Reduce(int minimumPrecedence = 1)
            {
                while (Operators.TryPeek(out var operation) && Precedence(operation) >= minimumPrecedence)
                {
                    Operators.Pop();
                    PushValue(ApplyOperator(operation));
                }
            }

            private double ApplyOperator(string operation)
            {
                var right = Values.Pop();

                return operation switch
                {
                    "+" => Values.Pop() + right,
                    "-" => Values.Pop() - right,
                    "*" => Values.Pop() * right,
                    "/" => Values.Pop() / right,
                    "&" => Math.Pow(Values.Pop(), right),
                    "negate" => -right,
                    _ => throw new FormatException()
                };
            }

            private void PushValue(double value)
            {
                if (!double.IsFinite(value))
                {
                    throw new FormatException();
                }

                Values.Push(value);
            }

            private static double ApplyFunction(string name, double value) => name switch
            {
                "log" => Math.Log10(value),
                "ln" => Math.Log(value),
                "exp" => Math.Exp(value),
                "sqrt" => Math.Sqrt(value),
                "abs" => Math.Abs(value),
                "atan" => Math.Atan(value),
                "acos" => Math.Acos(value),
                "asin" => Math.Asin(value),
                "sinh" => Math.Sinh(value),
                "cosh" => Math.Cosh(value),
                "tanh" => Math.Tanh(value),
                "tan" => Math.Tan(value),
                "sin" => Math.Sin(value),
                "cos" => Math.Cos(value),
                _ => throw new FormatException()
            };
        }
    }
}
