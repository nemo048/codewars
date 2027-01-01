using System.Collections.Generic;

public static class Kata
{
    public static string CalculateSpecial(int trailingDigit, int numberBase)
    {
        const string digits = "0123456789ABCDEF";
        var result = new Stack<char>();
        var digit = trailingDigit;
        var carry = 0;

        do
        {
            result.Push(digits[digit]);
            var product = digit * trailingDigit + carry;
            digit = product % numberBase;
            carry = product / numberBase;
        }
        while (digit != trailingDigit || carry != 0);

        return new string(result.ToArray());
    }
}
