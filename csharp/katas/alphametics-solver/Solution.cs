using System;
using System.Collections.Generic;
using System.Linq;

public class Cryptarithm
{
    public static string Alphametics(string s)
    {
        return new Solver(s).Solve();
    }

    private sealed class Solver
    {
        private readonly string _puzzle;
        private readonly string[] _addends;
        private readonly string _result;
        private readonly int[] _digits = new int['Z' + 1];
        private readonly bool[] _leadingLetters = new bool['Z' + 1];
        private readonly bool[] _usedDigits = new bool[10];

        private readonly Stack<Assignment> _assignments = new();

        // Column 1 holds the units. Each column starts with the previous carry.
        private int _column = 1;
        private int _row;
        private int _sum;

        private readonly record struct Assignment(char Letter, int Column, int Row, int Sum);

        public Solver(string puzzle)
        {
            _puzzle = puzzle;
            var sides = puzzle.Split(" = ");
            _addends = sides[0].Split(" + ");
            _result = sides[1];

            Array.Fill(_digits, -1);
            foreach (var word in _addends.Append(_result))
            {
                _leadingLetters[word[0]] = true;
            }
        }

        public string Solve()
        {
            var canContinue = true;
            while (!IsSolved && canContinue)
            {
                canContinue = Advance() || Backtrack();
            }

            if (!IsSolved)
            {
                throw new InvalidOperationException("The puzzle has no solution.");
            }

            return new string(_puzzle.Select(ReplaceLetter).ToArray());
        }

        private char ReplaceLetter(char symbol)
        {
            if (!char.IsAsciiLetterUpper(symbol))
            {
                return symbol;
            }

            return (char)('0' + _digits[symbol]);
        }

        private bool IsSolved => _column > _result.Length && _sum == 0;

        private bool Advance()
        {
            if (_column > _result.Length)
            {
                return false;
            }

            if (_row == _addends.Length)
            {
                return FinishColumn();
            }

            var word = _addends[_row];
            if (word.Length < _column)
            {
                _row++;

                return true;
            }

            var letter = word[^_column];
            if (_digits[letter] < 0 && !TryNextDigit(letter, 0))
            {
                return false;
            }

            _sum += _digits[letter];
            _row++;

            return true;
        }

        private bool FinishColumn()
        {
            var letter = _result[^_column];
            var digit = _sum % 10;
            if (_digits[letter] != digit && !TryAssign(letter, digit))
            {
                return false;
            }

            _sum /= 10;
            _column++;
            _row = 0;

            return true;
        }

        private bool TryNextDigit(char letter, int firstDigit)
        {
            var assigned = false;
            for (var digit = firstDigit; digit < 10 && !assigned; digit++)
            {
                assigned = TryAssign(letter, digit);
            }

            return assigned;
        }

        private bool TryAssign(char letter, int digit)
        {
            var isLeadingZero = digit == 0 && _leadingLetters[letter];
            if (_digits[letter] >= 0 || _usedDigits[digit] || isLeadingZero)
            {
                return false;
            }

            _assignments.Push(new Assignment(letter, _column, _row, _sum));
            _digits[letter] = digit;
            _usedDigits[digit] = true;

            return true;
        }

        private bool Backtrack()
        {
            var foundAlternative = false;
            while (!foundAlternative && _assignments.TryPop(out var assignment))
            {
                foundAlternative = RetryAssignment(assignment);
            }

            return foundAlternative;
        }

        private bool RetryAssignment(Assignment assignment)
        {
            var letter = assignment.Letter;
            var previousDigit = _digits[letter];
            _usedDigits[previousDigit] = false;
            _digits[letter] = -1;

            // The result digit is fixed by the sum. Only addends have alternatives.
            if (assignment.Row == _addends.Length)
            {
                return false;
            }

            _column = assignment.Column;
            _row = assignment.Row;
            _sum = assignment.Sum;

            return TryNextDigit(letter, previousDigit + 1);
        }
    }
}
