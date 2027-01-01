public class Spiralizor
{
    public static int[,] Spiralize(int size)
    {
        var spiral = new int[size, size];
        var row = 0;
        var column = 0;
        spiral[row, column] = 1;
        Draw(0, 1, size - 1);

        var direction = 1;
        for (var length = size - 1; length > 1; length -= 2)
        {
            Draw(direction, 0, length);
            Draw(0, -direction, length);
            direction = -direction;
        }

        if (size % 2 == 0)
        {
            Draw(direction, 0, 1);
        }

        return spiral;

        void Draw(int rowStep, int columnStep, int steps)
        {
            for (var step = 0; step < steps; step++)
            {
                row += rowStep;
                column += columnStep;
                spiral[row, column] = 1;
            }
        }
    }
}
