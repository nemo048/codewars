namespace Solution;

public class Calculator
{
    public static int LastDigit(int[] array)
    {
        if (array.Length == 0)
        {
            return 1;
        }

        var exponent = 1;
        for (var index = array.Length - 1; index > 0; index--)
        {
            var reducedBase = Reduce(array[index]);
            exponent = Reduce(Power(reducedBase, exponent));
        }

        return Power(array[0] % 10, exponent) % 10;
    }

    private static int Reduce(int value)
    {
        if (value < 2)
        {
            return value;
        }

        return 2 + (value - 2) % 4;
    }

    private static int Power(int value, int exponent)
    {
        var result = 1;
        for (var i = 0; i < exponent; i++)
        {
            result *= value;
        }

        return result;
    }
}
