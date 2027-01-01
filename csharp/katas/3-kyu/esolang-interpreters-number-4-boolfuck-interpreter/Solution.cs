using System.Collections.Generic;
using System.Text;

public class Boolfuck
{
    public static string interpret(string code, string input = "")
    {
        var machine = new Machine(input, MatchBrackets(code));
        var index = 0;
        while (index < code.Length)
        {
            index = machine.Execute(code[index], index);
        }

        return machine.Output.ToString();
    }

    private static int[] MatchBrackets(string code)
    {
        var matches = new int[code.Length];
        var openings = new Stack<int>();

        for (var index = 0; index < code.Length; index++)
        {
            MatchBracketAt(index);
        }

        return matches;

        void MatchBracketAt(int index)
        {
            if (code[index] == '[')
            {
                openings.Push(index);
            }
            else if (code[index] == ']')
            {
                var opening = openings.Pop();
                matches[opening] = index;
                matches[index] = opening;
            }
        }
    }

    private sealed class Machine(string input, int[] matches)
    {
        private HashSet<int> Ones { get; } = new();
        private int Position { get; set; }
        private int InputBit { get; set; }
        private int OutputBit { get; set; }
        public StringBuilder Output { get; } = new();

        private bool CurrentBit
        {
            get => Ones.Contains(Position);
            set
            {
                if (value)
                {
                    Ones.Add(Position);
                }
                else
                {
                    Ones.Remove(Position);
                }
            }
        }

        public int Execute(char command, int index)
        {
            switch (command)
            {
                case '<':
                    Position--;
                    break;
                case '>':
                    Position++;
                    break;
                case '+':
                    CurrentBit = !CurrentBit;
                    break;
                case ',':
                    CurrentBit = ReadBit();
                    break;
                case ';':
                    WriteBit();
                    break;
                case '[' when !CurrentBit:
                case ']' when CurrentBit:
                    return matches[index] + 1;
            }

            return index + 1;
        }

        private bool ReadBit()
        {
            var byteIndex = InputBit / 8;
            if (byteIndex >= input.Length)
            {
                return false;
            }

            var mask = 1 << (InputBit % 8);
            InputBit++;

            return (input[byteIndex] & mask) != 0;
        }

        private void WriteBit()
        {
            if (OutputBit == 0)
            {
                Output.Append('\0');
            }

            if (CurrentBit)
            {
                Output[Output.Length - 1] |= (char)(1 << OutputBit);
            }

            OutputBit = (OutputBit + 1) % 8;
        }
    }
}
