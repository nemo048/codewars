using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

public class AssemblerInterpreter
{
    [return: MaybeNull]
    public static string Interpret(string input)
    {
        var instructions = new List<Instruction>();
        var labels = new Dictionary<string, int>();
        foreach (var line in input.Split('\n'))
        {
            ParseLine(line, instructions, labels);
        }

        var machine = new Machine(labels);
        while (machine.Position < instructions.Count && !machine.Halted)
        {
            machine.Execute(instructions[machine.Position]);
        }

        if (!machine.Halted)
        {
            return null;
        }

        return machine.Message;
    }

    private sealed record Instruction(string Operation, string[] Arguments);

    private static void ParseLine(string line, List<Instruction> instructions, Dictionary<string, int> labels)
    {
        var tokens = Regex.Matches(line, @"'[^']*'|;.*|[^\s,;':]+:?")
            .Select(match => match.Value)
            .TakeWhile(token => !token.StartsWith(';'))
            .ToArray();

        if (tokens.Length > 0 && tokens[0].EndsWith(':'))
        {
            labels.Add(tokens[0][..^1], instructions.Count);
            tokens = tokens[1..];
        }

        if (tokens.Length > 0)
        {
            instructions.Add(new Instruction(tokens[0], tokens[1..]));
        }
    }

    private sealed class Machine(Dictionary<string, int> labels)
    {
        private Dictionary<string, long> Registers { get; } = new();
        private Stack<int> ReturnAddresses { get; } = new();
        private int Comparison { get; set; }
        public int Position { get; private set; }
        public bool Halted { get; private set; }
        public string Message { get; private set; } = "";

        public void Execute(Instruction instruction)
        {
            var (operation, args) = instruction;
            Position++;

            switch (operation)
            {
                case "end":
                    Halted = true;
                    break;
                case "msg":
                    Message = string.Concat(args.Select(FormatArgument));
                    break;
                case "cmp":
                    Comparison = Read(args[0]).CompareTo(Read(args[1]));
                    break;
                case "call":
                    ReturnAddresses.Push(Position);
                    Position = labels[args[0]];
                    break;
                case "ret":
                    Position = ReturnAddresses.Pop();
                    break;
                case ['j', ..]:
                    Jump(operation, args[0]);
                    break;
                default:
                    UpdateRegister(operation, args);
                    break;
            }
        }

        private void UpdateRegister(string operation, string[] args)
        {
            var target = args[0];
            Registers[target] = operation switch
            {
                "mov" => Read(args[1]),
                "inc" => Registers[target] + 1,
                "dec" => Registers[target] - 1,
                "add" => Registers[target] + Read(args[1]),
                "sub" => Registers[target] - Read(args[1]),
                "mul" => Registers[target] * Read(args[1]),
                "div" => Registers[target] / Read(args[1]),
                _ => throw new InvalidOperationException(operation)
            };
        }

        private void Jump(string operation, string label)
        {
            var shouldJump = operation switch
            {
                "jmp" => true,
                "jne" => Comparison != 0,
                "je" => Comparison == 0,
                "jge" => Comparison >= 0,
                "jg" => Comparison > 0,
                "jle" => Comparison <= 0,
                "jl" => Comparison < 0,
                _ => throw new InvalidOperationException(operation)
            };

            if (shouldJump)
            {
                Position = labels[label];
            }
        }

        private long Read(string operand)
        {
            if (long.TryParse(operand, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }

            return Registers[operand];
        }

        private string FormatArgument(string argument)
        {
            if (argument.StartsWith('\''))
            {
                return argument[1..^1];
            }

            return Read(argument).ToString(CultureInfo.InvariantCulture);
        }
    }
}
