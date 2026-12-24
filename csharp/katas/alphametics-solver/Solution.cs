using System;
using System.Collections.Generic;
using System.Linq;

public class Cryptarithm
{
    private sealed record Puzzle(string[] Addends, string Result);

    private sealed record DigitMap(int[] ByLetter, bool[] Used, bool[] LeadingLetters);

    // Column 1 holds the units. Each column starts with the previous carry.
    private readonly record struct Position(int Column, int Row, int Sum);

    private readonly record struct Assignment(char Letter, Position Before);

    private sealed record SearchState(DigitMap Digits, Stack<Assignment> History)
    {
        public Position Current { get; set; } = new(1, 0, 0);
    }

    public static string Alphametics(string s)
    {
        var puzzle = ParsePuzzle(s);
        var digits = CreateDigitMap(puzzle);
        var state = new SearchState(digits, new Stack<Assignment>());

        Solve(puzzle, state);

        return new string(s.Select(symbol => ReplaceLetter(symbol, digits)).ToArray());
    }

    private static Puzzle ParsePuzzle(string equation)
    {
        var sides = equation.Split(" = ");
        var addends = sides[0].Split(" + ");

        return new Puzzle(addends, sides[1]);
    }

    private static DigitMap CreateDigitMap(Puzzle puzzle)
    {
        var byLetter = new int['Z' + 1];
        Array.Fill(byLetter, -1);

        var leadingLetters = new bool[byLetter.Length];
        foreach (var word in puzzle.Addends.Append(puzzle.Result))
        {
            leadingLetters[word[0]] = true;
        }

        return new DigitMap(byLetter, new bool[10], leadingLetters);
    }

    private static char ReplaceLetter(char symbol, DigitMap digits)
    {
        if (!char.IsAsciiLetterUpper(symbol))
        {
            return symbol;
        }

        return (char)('0' + digits.ByLetter[symbol]);
    }

    private static void Solve(Puzzle puzzle, SearchState state)
    {
        var canContinue = true;
        while (canContinue && !IsSolved(puzzle, state.Current))
        {
            canContinue = Advance(puzzle, state) || Backtrack(puzzle, state);
        }

        if (!canContinue)
        {
            throw new InvalidOperationException("The puzzle has no solution.");
        }
    }

    private static bool IsSolved(Puzzle puzzle, Position position)
    {
        return position.Column > puzzle.Result.Length && position.Sum == 0;
    }

    private static bool Advance(Puzzle puzzle, SearchState state)
    {
        var (column, row, sum) = state.Current;
        if (column > puzzle.Result.Length)
        {
            return false;
        }

        if (row == puzzle.Addends.Length)
        {
            return FinishColumn(puzzle, state);
        }

        var word = puzzle.Addends[row];
        if (word.Length < column)
        {
            state.Current = new Position(column, row + 1, sum);

            return true;
        }

        var letter = word[^column];
        if (state.Digits.ByLetter[letter] < 0 && !TryNextDigit(state, letter, 0))
        {
            return false;
        }

        state.Current = new Position(column, row + 1, sum + state.Digits.ByLetter[letter]);

        return true;
    }

    private static bool FinishColumn(Puzzle puzzle, SearchState state)
    {
        var (column, _, sum) = state.Current;
        var letter = puzzle.Result[^column];
        var digit = sum % 10;
        if (state.Digits.ByLetter[letter] != digit && !TryAssign(state, letter, digit))
        {
            return false;
        }

        state.Current = new Position(column + 1, 0, sum / 10);

        return true;
    }

    private static bool TryNextDigit(SearchState state, char letter, int firstDigit)
    {
        var assigned = false;
        for (var digit = firstDigit; digit < 10 && !assigned; digit++)
        {
            assigned = TryAssign(state, letter, digit);
        }

        return assigned;
    }

    private static bool TryAssign(SearchState state, char letter, int digit)
    {
        var digits = state.Digits;
        var isLeadingZero = digit == 0 && digits.LeadingLetters[letter];
        if (digits.ByLetter[letter] >= 0 || digits.Used[digit] || isLeadingZero)
        {
            return false;
        }

        state.History.Push(new Assignment(letter, state.Current));
        digits.ByLetter[letter] = digit;
        digits.Used[digit] = true;

        return true;
    }

    private static bool Backtrack(Puzzle puzzle, SearchState state)
    {
        var foundAlternative = false;
        while (!foundAlternative && state.History.TryPop(out var assignment))
        {
            foundAlternative = RetryAssignment(puzzle, state, assignment);
        }

        return foundAlternative;
    }

    private static bool RetryAssignment(Puzzle puzzle, SearchState state, Assignment assignment)
    {
        var letter = assignment.Letter;
        var previousDigit = state.Digits.ByLetter[letter];
        state.Digits.Used[previousDigit] = false;
        state.Digits.ByLetter[letter] = -1;

        // The result digit is fixed by the sum. Only addends have alternatives.
        if (assignment.Before.Row == puzzle.Addends.Length)
        {
            return false;
        }

        state.Current = assignment.Before;

        return TryNextDigit(state, letter, previousDigit + 1);
    }
}
