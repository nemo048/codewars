using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

public class RegExpParser
{
    [return: MaybeNull]
    public static Reg.Exp parse(string input)
    {
        var groups = new Stack<Group>();
        groups.Push(new Group());

        var index = 0;
        while (index < input.Length && ReadToken(input, ref index, groups))
        {
            index++;
        }

        if (index != input.Length || groups.Count != 1)
        {
            return null;
        }

        return groups.Pop().Finish();
    }

    private static bool ReadToken(string input, ref int index, Stack<Group> groups)
    {
        var token = input[index];
        if (token == '(')
        {
            groups.Push(new Group());

            return true;
        }

        if (token == '|' && !IsBoundaryPipe(input, index))
        {
            return groups.Peek().StartAlternative();
        }

        var atom = token switch
        {
            ')' when groups.Count > 1 => groups.Pop().Finish(),
            ')' or '*' => null,
            '.' => Reg.any(),
            _ => Reg.normal(token)
        };

        if (atom is null)
        {
            return false;
        }

        if (index + 1 < input.Length && input[index + 1] == '*')
        {
            atom = Reg.zeroOrMore(atom);
            index++;
        }

        groups.Peek().Items.Add(atom);

        return true;
    }

    private static bool IsBoundaryPipe(string input, int index)
    {
        var atStart = index == 0 || input[index - 1] == '(';
        var atEnd = index + 1 == input.Length || input[index + 1] == ')';
        if (atStart)
        {
            return !atEnd && input[index + 1] is not ('|' or '*');
        }

        return atEnd && input[index - 1] != '|';
    }

    private sealed class Group
    {
        public List<Reg.Exp> Items { get; } = [];

        [MaybeNull]
        private Reg.Exp Left { get; set; }

        public bool StartAlternative()
        {
            if (Left is not null || Items.Count == 0)
            {
                return false;
            }

            Left = BuildSequence();
            Items.Clear();

            return true;
        }

        [return: MaybeNull]
        public Reg.Exp Finish()
        {
            if (Items.Count == 0)
            {
                return null;
            }

            var sequence = BuildSequence();
            if (Left is null)
            {
                return sequence;
            }

            return Reg.or(Left, sequence);
        }

        private Reg.Exp BuildSequence()
        {
            if (Items.Count == 1)
            {
                return Items[0];
            }

            var sequence = Reg.str(Items[0]);
            for (var index = 1; index < Items.Count; index++)
            {
                Reg.add(sequence, Items[index]);
            }

            return sequence;
        }
    }
}
