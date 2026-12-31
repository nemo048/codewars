using System.Collections.Generic;

public static class Reg
{
    public abstract class Exp
    {
        public abstract override string ToString();
    }

    private sealed class Literal(char value) : Exp
    {
        public override string ToString() => value.ToString();
    }

    private sealed class Any : Exp
    {
        public override string ToString() => ".";
    }

    private sealed class Repeat(Exp atom) : Exp
    {
        public override string ToString() => $"{atom}*";
    }

    private sealed class Choice(Exp left, Exp right) : Exp
    {
        public override string ToString() => $"({left}|{right})";
    }

    public sealed class Str(Exp first) : Exp
    {
        internal List<Exp> Items { get; } = [first];

        public override string ToString() => $"({string.Concat(Items)})";
    }

    public static Exp normal(char value) => new Literal(value);

    public static Exp any() => new Any();

    public static Exp zeroOrMore(Exp atom) => new Repeat(atom);

    public static Exp or(Exp left, Exp right) => new Choice(left, right);

    public static Str str(Exp first) => new(first);

    public static Str add(Str sequence, Exp next)
    {
        sequence.Items.Add(next);

        return sequence;
    }
}
