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

    public static T[][] Copy2dArray<T>(this T[][] array) where T: new()
    {
        if (array.Length == 0)
            return Array.Empty<T[]>();
        
        var length = array.Length;
        var width = array[0].Length;

        var newArray = new T[length][];
        for (int r = 0; r < length; r++)
        {
            newArray[r] = new T[width];
            array[r].CopyTo(newArray[r]);
        }

        return newArray;
    }
}