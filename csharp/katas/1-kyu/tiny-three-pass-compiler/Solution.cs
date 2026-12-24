using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CompilerKata;

public class Compiler
{
    public Ast pass1(string prog)
    {
        var end = prog.IndexOf(']');
        var arguments = new Dictionary<string, int>();
        foreach (Match name in Regex.Matches(prog[..end], @"\w+"))
        {
            arguments.Add(name.Value, arguments.Count);
        }

        return new Parser(arguments).Parse(prog[(end + 1)..]);
    }

    public Ast pass2(Ast ast)
    {
        var values = new Stack<Ast>();
        foreach (var node in PostOrder(ast))
        {
            values.Push(Fold(node, values));
        }

        return values.Pop();
    }

    public List<string> pass3(Ast ast)
    {
        var code = new List<string>();
        foreach (var node in PostOrder(ast))
        {
            Emit(node, code);
        }

        return code;
    }

    private static IEnumerable<Ast> PostOrder(Ast root)
    {
        var pending = new Stack<(Ast Node, bool Expanded)>();
        pending.Push((root, false));

        while (pending.Count > 0)
        {
            yield return NextNode(pending);
        }
    }

    private static Ast NextNode(Stack<(Ast Node, bool Expanded)> pending)
    {
        while (pending.Peek() is (BinOp binary, false))
        {
            pending.Pop();
            pending.Push((binary, true));
            pending.Push((binary.b(), false));
            pending.Push((binary.a(), false));
        }

        return pending.Pop().Node;
    }

    private static Ast Fold(Ast node, Stack<Ast> values)
    {
        if (node is UnOp)
        {
            return node;
        }

        var right = values.Pop();
        var left = values.Pop();
        if (left.op() != "imm" || right.op() != "imm")
        {
            return new BinOp(node.op(), left, right);
        }

        var a = ((UnOp)left).n();
        var b = ((UnOp)right).n();
        var value = node.op() switch
        {
            "+" => a + b,
            "-" => a - b,
            "*" => a * b,
            "/" => a / b,
            _ => throw new InvalidOperationException()
        };

        return new UnOp("imm", value);
    }

    private static void Emit(Ast node, List<string> code)
    {
        if (node is UnOp operand)
        {
            EmitLoad(operand, code);

            return;
        }

        code.Add("SW");
        code.Add("PO");
        code.Add(node.op() switch
        {
            "+" => "AD",
            "-" => "SU",
            "*" => "MU",
            "/" => "DI",
            _ => throw new InvalidOperationException()
        });
    }

    private static void EmitLoad(UnOp operand, List<string> code)
    {
        if (code.Count > 0)
        {
            code.Add("PU");
        }

        code.Add(operand.op() switch
        {
            "imm" => $"IM {operand.n()}",
            "arg" => $"AR {operand.n()}",
            _ => throw new InvalidOperationException()
        });
    }

    private sealed class Parser(Dictionary<string, int> arguments)
    {
        private Stack<Ast> Values { get; } = new();
        private Stack<string> Operators { get; } = new();

        public Ast Parse(string expression)
        {
            foreach (Match token in Regex.Matches(expression, @"\w+|[-+*/()]"))
            {
                ReadToken(token.Value);
            }

            while (Operators.Count > 0)
            {
                ApplyOperator();
            }

            return Values.Pop();
        }

        private void ReadToken(string token)
        {
            if (arguments.TryGetValue(token, out var index))
            {
                Values.Push(new UnOp("arg", index));

                return;
            }

            if (int.TryParse(token, out var value))
            {
                Values.Push(new UnOp("imm", value));

                return;
            }

            if (token == "(")
            {
                Operators.Push(token);

                return;
            }

            ReadOperator(token);
        }

        private void ReadOperator(string token)
        {
            while (ShouldApplyOperator(token))
            {
                ApplyOperator();
            }

            if (token == ")")
            {
                Operators.Pop();

                return;
            }

            Operators.Push(token);
        }

        private bool ShouldApplyOperator(string token)
        {
            return Operators.TryPeek(out var top) && top != "(" && Priority(top) >= Priority(token);
        }

        private void ApplyOperator()
        {
            var right = Values.Pop();
            var left = Values.Pop();
            Values.Push(new BinOp(Operators.Pop(), left, right));
        }

        private static int Priority(string token) => token switch
        {
            "*" or "/" => 2,
            "+" or "-" => 1,
            ")" => 0,
            _ => throw new InvalidOperationException()
        };
    }
}
