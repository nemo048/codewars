using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace InterpreterKata;

public class Interpreter
{
    private Dictionary<string, double> Variables { get; } = new();
    private Dictionary<string, Function> Functions { get; } = new();

    public double? input(string input)
    {
        const string pattern = @"=>|[A-Za-z_][A-Za-z_0-9]*|[0-9]+\.?[0-9]*|\.[0-9]+|\S";
        var tokens = Regex.Matches(input, pattern).ToArray();
        if (tokens.Length == 0)
        {
            return null;
        }

        if (tokens[0].Value == "fn")
        {
            DefineFunction(tokens);

            return null;
        }

        var code = new Parser(tokens, Functions).Parse();

        return Evaluate(code);
    }

    private double Evaluate(List<Instruction> code)
    {
        var root = new Frame(code, Variables);
        var frames = new Stack<Frame>();
        var values = new Stack<double>();
        frames.Push(root);

        while (frames.TryPeek(out var frame))
        {
            ExecuteStep(frame, frames, values);
        }

        foreach (var (name, value) in root.Assignments)
        {
            Variables[name] = value;
        }

        return values.Pop();
    }

    private void DefineFunction(Match[] tokens)
    {
        var arrow = Array.FindIndex(tokens, token => token.Value == "=>");
        if (arrow < 2)
        {
            throw new FormatException("Expected a function name and '=>'.");
        }

        var name = Identifier(tokens[1].Value);
        var parameters = tokens[2..arrow].Select(token => Identifier(token.Value)).ToArray();
        var locals = parameters.ToHashSet();
        if (Variables.ContainsKey(name) || locals.Count != parameters.Length)
        {
            throw new FormatException("Conflicting name or repeated parameter.");
        }

        var body = new Parser(tokens[(arrow + 1)..], Functions, locals).Parse();
        Functions[name] = new Function(parameters, body);
    }

    private static string Identifier(string token)
    {
        var validStart = token.Length > 0 && (char.IsAsciiLetter(token[0]) || token[0] == '_');
        if (!validStart || token == "fn")
        {
            throw new FormatException($"Expected an identifier, found '{token}'.");
        }

        return token;
    }

    private abstract record Instruction;
    private sealed record Constant(double Value) : Instruction;
    private sealed record Load(string Name) : Instruction;
    private sealed record Store(string Name) : Instruction;
    private sealed record Binary(string Operator) : Instruction;
    private sealed record Call(string Name, int Arity) : Instruction;

    private sealed record Function(string[] Parameters, List<Instruction> Body);

    private sealed class Parser(
        Match[] tokens,
        Dictionary<string, Function> functions,
        [AllowNull] HashSet<string> parameters = null)
    {
        private Stack<Action> Pending { get; } = new();
        private List<Instruction> Code { get; } = new();
        private int Position { get; set; }
        private string Next => tokens.ElementAtOrDefault(Position)?.Value ?? "";

        public List<Instruction> Parse()
        {
            ScheduleExpression();
            while (Pending.TryPop(out var step))
            {
                step();
            }

            if (Position != tokens.Length)
            {
                throw new FormatException($"Unexpected token '{Next}'.");
            }

            return Code;
        }

        private void ScheduleExpression(int minimum = 1)
        {
            Pending.Push(() => ReadOperator(minimum));
            Pending.Push(() => ReadOperand(minimum == 1));
        }

        private void ReadOperator(int minimum)
        {
            var priority = Next switch
            {
                "+" or "-" => 1,
                "*" or "/" or "%" => 2,
                _ => 0
            };
            if (priority < minimum)
            {
                return;
            }

            var operation = new Binary(tokens[Position++].Value);
            Pending.Push(() => ReadOperator(minimum));
            Pending.Push(() => Code.Add(operation));
            ScheduleExpression(priority + 1);
        }

        private void ReadOperand(bool allowAssignment)
        {
            var token = Next;
            Position++;
            if (token == "(")
            {
                Pending.Push(CloseGroup);
                ScheduleExpression();

                return;
            }

            var isNumber = token.Length > 0 && (char.IsAsciiDigit(token[0]) || token[0] == '.');
            if (isNumber)
            {
                var value = double.Parse(token, CultureInfo.InvariantCulture);
                Code.Add(new Constant(value));

                return;
            }

            ReadName(Identifier(token), allowAssignment);
        }

        private void CloseGroup()
        {
            if (Next != ")")
            {
                throw new FormatException("Expected ')'.");
            }

            Position++;
        }

        private void ReadName(string name, bool allowAssignment)
        {
            var local = parameters != null && parameters.Contains(name);
            if (!local && functions.TryGetValue(name, out var function))
            {
                ScheduleCall(name, function.Parameters.Length);

                return;
            }

            if (parameters != null && !local)
            {
                throw new FormatException($"Unknown parameter '{name}'.");
            }

            if (allowAssignment && Next == "=")
            {
                Position++;
                Pending.Push(() => Code.Add(new Store(name)));
                ScheduleExpression();

                return;
            }

            Code.Add(new Load(name));
        }

        private void ScheduleCall(string name, int arity)
        {
            Pending.Push(() => Code.Add(new Call(name, arity)));
            for (var i = 0; i < arity; i++)
            {
                Pending.Push(ReadArgument);
            }
        }

        private void ReadArgument()
        {
            var previous = tokens[Position - 1];
            if (Position == tokens.Length || tokens[Position].Index == previous.Index + previous.Length)
            {
                throw new FormatException("Expected a space followed by an argument.");
            }

            ReadOperand(allowAssignment: true);
        }
    }

    private sealed record Frame(List<Instruction> Code, Dictionary<string, double> Bindings)
    {
        public int Position { get; set; }
        public Dictionary<string, double> Assignments { get; } = new();

        public double Read(string name)
        {
            if (Assignments.TryGetValue(name, out var value))
            {
                return value;
            }

            return Bindings[name];
        }
    }

    private void ExecuteStep(Frame frame, Stack<Frame> frames, Stack<double> values)
    {
        if (frame.Position == frame.Code.Count)
        {
            frames.Pop();

            return;
        }

        switch (frame.Code[frame.Position++])
        {
            case Constant number:
                values.Push(number.Value);
                break;
            case Load variable:
                values.Push(frame.Read(variable.Name));
                break;
            case Store assignment:
                frame.Assignments[assignment.Name] = values.Peek();
                break;
            case Binary operation:
                var right = values.Pop();
                values.Push(Apply(operation.Operator, values.Pop(), right));
                break;
            case Call call:
                frames.Push(EnterFunction(call, values, frames.Count));
                break;
        }
    }

    private Frame EnterFunction(Call call, Stack<double> values, int depth)
    {
        var function = Functions[call.Name];
        if (depth > Functions.Count || function.Parameters.Length != call.Arity)
        {
            throw new InvalidOperationException($"Recursive or incompatible call to '{call.Name}'.");
        }

        var locals = new Dictionary<string, double>();
        for (var i = call.Arity - 1; i >= 0; i--)
        {
            locals[function.Parameters[i]] = values.Pop();
        }

        return new Frame(function.Body, locals);
    }

    private static double Apply(string operation, double left, double right)
    {
        return operation switch
        {
            "+" => left + right,
            "-" => left - right,
            "*" => left * right,
            "/" => left / right,
            "%" => left % right,
            _ => throw new InvalidOperationException()
        };
    }
}
