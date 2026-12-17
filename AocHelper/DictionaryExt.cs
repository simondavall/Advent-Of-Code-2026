using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AocHelper;

public static class DictionaryExt
{
    public static void FastAdd<TKey, TValue, TCollection>(this Dictionary<TKey, TCollection> dictionary, TKey key, TValue value) 
        where TKey : notnull 
        where TCollection : ICollection<TValue>, new()
    {
        ref var collection = ref CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out bool exists);
        
        if (!exists || collection is null)
            collection = new TCollection { value };
        else
            collection.Add(value);
    }
    
    /// <summary>
    /// Try adding a value to the dictionary. If it fails it returns 'false' and returns the current value in the out parameter.
    /// If it succeeds it just returns 'true' and the out parameter contains the value just added.
    /// </summary>
    /// <param name="dictionary"></param>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <param name="currentValue"></param>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <returns></returns>
    public static bool TryFastAdd<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, TValue value, out TValue currentValue)
        where TKey : notnull
    {
        ref var refValue = ref CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out bool exists);

        if (!exists)
            refValue = value;

        currentValue = refValue!;

        return !exists;
    }
    
    /// <summary>
    /// Used to increment an integer counter in a dictionary.
    /// Define the dictionary like this:
    ///     private static Dictionary<TKey, int> dict = [];
    /// and increment using:
    ///     dict.FastIncrement(key);
    /// </summary>
    /// <param name="dictionary"></param>
    /// <param name="key"></param>
    /// <typeparam name="TKey"></typeparam>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void FastIncrement<TKey>(this Dictionary<TKey, int> dictionary, TKey key) where TKey : notnull
    {
        CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out _)++;
    }
    
    /// <summary>
    /// Forces uniquness in the value collection
    /// </summary>
    /// <param name="dictionary"></param>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <typeparam name="TCollection"></typeparam>
    public static bool FastAddUnique<TKey, TValue, TCollection>(this Dictionary<TKey, TCollection> dictionary, TKey key, TValue value)
        where TKey : notnull
        where TCollection : ICollection<TValue>, new()
    {
        ref var collection = ref CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out var exists);

        if (!exists || collection is null)
        {
            collection = new TCollection { value };
            return true;
        }
        else if (!collection.Contains(value))
        {
            collection.Add(value);
            return true;
        }

        return false;
    }
    
    public static void CopyFrom<TKey, TValue>(this Dictionary<TKey, TValue> destination, Dictionary<TKey, TValue> source)
        where TKey : notnull
    {
        if (ReferenceEquals(destination, source))
            return;

        destination.Clear();
        destination.EnsureCapacity(source.Count);

        foreach (var pair in source) {
            destination.Add(pair.Key, pair.Value);
        }
    }
}
