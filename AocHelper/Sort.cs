using System.Collections.Generic;
using System.Diagnostics.Metrics;

namespace AocHelper;

public static class Sort
{
    /// <summary>
    /// A quick sort that doesn't allocate any memory.
    /// It rearranges the existing string.
    /// User must ensure the underlying string is not used whilst
    /// this sort is running.
    /// </summary>
    /// <param name="str">String to sort</param>
    /// <returns></returns>
    private static string Quicksort(this string str)
    {
        Quicksort(GetSpan(str), 0, str.Length - 1);
        return str;
    }

    private static string Quicksort(this string str, IComparer<char> comparer)
    {
        Quicksort(GetSpan(str), 0, str.Length - 1, comparer);
        return str;
    }

    // private static void Quicksort(Span<char> list, int low, int high)
    // {
    //     if (low > high)
    //         return;
    //
    //     var middle = Split(list, low, high);
    //     Quicksort(list, low, middle - 1);
    //     Quicksort(list, middle + 1, high);
    // }
    
    /// <summary>
    /// Standard quicksort
    /// </summary>
    /// <param name="list">List of items to sort. Must have IComparable</param>
    /// <param name="low"></param>
    /// <param name="high"></param>
    public static int Quicksort<T>(Span<T> list, int low, int high) where T : IComparable<T>
    {
        var sortingCost = 0;
        if (low > high)
            return sortingCost;

        (int middle, int cost) = Split(list, low, high);
        sortingCost += cost;
        sortingCost += Quicksort(list, low, middle - 1);
        sortingCost += Quicksort(list, middle + 1, high);
        return sortingCost;
    }
    
    public static void Quicksort<T>(Span<T> list, int low, int high, IComparer<T> comparer)
    {
        if (low > high)
            return;

        var middle = Split(list, low, high, comparer);
        Quicksort(list, low, middle - 1, comparer);
        Quicksort(list, middle + 1, high, comparer);
    }

    
    private static (int middle, int cost) Split<T>(Span<T> list, int low, int high) where T : IComparable<T>
    {
        var counter = 0;
        var partElement = list[low];

        while(true){
            while (low < high && partElement.CompareTo(list[high]) == 1)
                high--;
            if (low >= high)
                break;
            list[low++] = list[high];
            counter++;

            while(low < high && list[low].CompareTo(partElement) == 1)
                low++;
            if (low >= high)
                break;
            list[high--] = list[low];
            counter++;
        }

        list[high] = partElement;
        return (high, counter);
    }
    
    private static int Split<T>(Span<T> list, int low, int high, IComparer<T> comparer)
    {
        var partElement = list[low];

        while(true){
            while (low < high && comparer.Compare(partElement, list[high]) == 1)
                high--;
            if (low >= high)
                break;
            list[low++] = list[high];

            while(low < high && comparer.Compare(list[low], partElement) == 1)
                low++;
            if (low >= high)
                break;
            list[high--] = list[low];
        }

        list[high] = partElement;
        return high;
    }
    
    /// <summary>
    /// Danger: Unsafe creates a mutable string. User must make sure the string is not used outside this span's usage.
    /// </summary>
    /// <param name="str"></param>
    /// <returns>mutable Span&lt;char&gt; of str</returns>
    private static unsafe Span<char> GetSpan(string str)
    {
        if (str.Length == 0)
            throw new Exception();
        
        fixed (char* strPtr = &str.AsSpan()[0])
            return new Span<char>(strPtr, str.Length);
    }
    
    public static long InsertionSort<T>(Span<T> array) where T : IComparable<T>
    {
        long counter = 0;
        for (int i = 1; i < array.Length; i++) {
            var key = array[i];
            var j = i - 1;

            while (j >= 0 && array[j].CompareTo(key) > 0) {
                array[j + 1] = array[j];
                counter++;
                j--;
            }

            array[j + 1] = key;
        }

        return counter;
    }
}