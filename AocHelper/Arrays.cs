using System.Numerics;

namespace AocHelper;

public static class ArrayExtensions
{
    public static bool ContainsSameValuesAs<T>(this T[] array, T[] other)
        where T : IEqualityOperators<T, T, bool>
    {
        if (array.Length != other.Length)
            return false;

        for (int i = 0; i < array.Length; i++) {
            if (array[i] != other[i])
                return false;
        }

        return true;
    }
}