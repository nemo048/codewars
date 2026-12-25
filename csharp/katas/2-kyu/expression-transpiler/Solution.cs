using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public class Transpiler
{
    public static string transpile(string expression)
    {
        var tokens = Regex.Matches(expression, @"[A-Za-z0-9_]+|->|[^ \n]")
            .Select(match => match.Value)
            .ToArray();

        try
        {
            return new Parser(tokens).ReadCall();
        }
        catch (FormatException)
        {
            return "";
        }
    }

    private sealed class Parser(string[] tokens)
    {
        private int Position { get; set; }

        public string ReadCall()
        {
            var target = ReadExpression();
            var arguments = ReadArguments();
            if (Position != tokens.Length)
            {
                throw new FormatException();
            }

            return $"{target}({string.Join(",", arguments)})";
        }

        private List<string> ReadArguments()
        {
            if (!Take("("))
            {
                return [ReadLambda()];
            }

            var arguments = new List<string>();
            if (!Take(")"))
            {
                arguments = ReadList(ReadExpression);
                Expect(")");
            }

            if (Peek() == "{")
            {
                arguments.Add(ReadLambda());
            }

            return arguments;
        }

        private List<string> ReadList(Func<string> readItem)
        {
            var items = new List<string> { readItem() };
            while (Take(","))
            {
                items.Add(readItem());
            }

            return items;
        }

        private string ReadExpression()
        {
            if (Peek() == "{")
            {
                return ReadLambda();
            }

            return ReadNameOrNumber();
        }

        private string ReadLambda()
        {
            Expect("{");
            if (Take("}"))
            {
                return "(){}";
            }

            var parameters = "";
            if (Peek(1) is "," or "->")
            {
                parameters = string.Join(",", ReadList(ReadNameOrNumber));
                Expect("->");
            }

            var body = new StringBuilder();
            while (!Take("}"))
            {
                body.Append(ReadNameOrNumber()).Append(';');
            }

            return $"({parameters}){{{body}}}";
        }

        private string ReadNameOrNumber()
        {
            var token = Peek();
            if (token.Length == 0)
            {
                throw new FormatException();
            }

            var isName = char.IsAsciiLetter(token[0]) || token[0] == '_';
            if (!isName && !token.All(char.IsAsciiDigit))
            {
                throw new FormatException();
            }

            Position++;

            return token;
        }

        private string Peek(int offset = 0)
        {
            if (Position + offset >= tokens.Length)
            {
                return "";
            }

            return tokens[Position + offset];
        }

        private bool Take(string token)
        {
            if (Peek() != token)
            {
                return false;
            }

            Position++;

            return true;
        }

        private void Expect(string token)
        {
            if (!Take(token))
            {
                throw new FormatException();
            }
        }
    }
}
