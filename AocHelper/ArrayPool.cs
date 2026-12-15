using System.Buffers;

namespace AocHelper;

public static class ArrayPool
{
    public static char[][] RentGridCopy(char[][] original)
    {
        char[][] copy = ArrayPool<char[]>.Shared.Rent(original.Length);

        for (int r = 0; r < original.Length; r++) {
            copy[r] = ArrayPool<char>.Shared.Rent(original[r].Length);
            original[r].AsSpan().CopyTo(copy[r]);
        }

        return copy;
    }

    public static void ReturnGridCopy(char[][] copy, int rows)
    {
        for (int r = 0; r < rows; r++)
            ArrayPool<char>.Shared.Return(copy[r]);

        ArrayPool<char[]>.Shared.Return(copy, clearArray: true);
    }
}