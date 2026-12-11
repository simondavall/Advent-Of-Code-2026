using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AocHelper;

public static class DictionaryExt
{
    public static void FastAdd<TKey, TValue, TCollection>(this Dictionary<TKey, TCollection> dictionary, TKey key, TValue value) 
        where TKey : notnull 
        where TCollection : ICollection<TValue>, new()
    {
        ref var collection = ref CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out var exists);
        
        if (!exists || collection is null)
            collection = new TCollection { value };
        else
            collection.Add(value);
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
}