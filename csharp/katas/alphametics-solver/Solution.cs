using System;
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
            if (!SolveColumn(1, 0, 0))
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

        // Column 1 is the units column. The running sum starts with the incoming carry.
        private bool SolveColumn(int column, int row, int sum)
        {
            if (column > _result.Length)
            {

                return sum == 0;
            }

            if (row == _addends.Length)
            {

                return CheckResultDigit(column, sum);
            }

            var word = _addends[row];
            if (word.Length < column)
            {

                return SolveColumn(column, row + 1, sum);
            }

            var letter = word[^column];
            if (_digits[letter] >= 0)
            {

                return SolveColumn(column, row + 1, sum + _digits[letter]);
            }

            return TryAddendDigits(letter, column, row, sum);
        }

        private bool TryAddendDigits(char letter, int column, int row, int sum)
        {
            var solved = false;
            for (var digit = 0; digit < 10 && !solved; digit++)
            {
                solved = TryDigit(letter, digit, column, row + 1, sum + digit);
            }

            return solved;
        }

        private bool TryDigit(char letter, int digit, int nextColumn, int nextRow, int nextSum)
        {
            if (!TryAssign(letter, digit))
            {

                return false;
            }

            if (SolveColumn(nextColumn, nextRow, nextSum))
            {

                return true;
            }

            Unassign(letter);

            return false;
        }

        private bool CheckResultDigit(int column, int sum)
        {
            var letter = _result[^column];
            var digit = sum % 10;
            var carry = sum / 10;

            if (_digits[letter] >= 0)
            {

                return _digits[letter] == digit && SolveColumn(column + 1, 0, carry);
            }

            return TryDigit(letter, digit, column + 1, 0, carry);
        }

        private bool TryAssign(char letter, int digit)
        {
            var isLeadingZero = digit == 0 && _leadingLetters[letter];
            if (_usedDigits[digit] || isLeadingZero)
            {

                return false;
            }

            _digits[letter] = digit;
            _usedDigits[digit] = true;

            return true;
        }

        private void Unassign(char letter)
        {
            _usedDigits[_digits[letter]] = false;
            _digits[letter] = -1;
        }
    }
}
