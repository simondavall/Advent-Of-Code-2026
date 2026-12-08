using System.Runtime.InteropServices;

namespace AocHelper;

public static class DictionaryExt
{
    public static void FastAdd<TKey, TValue, TCollection>(this Dictionary<TKey, TCollection> dictionary, TKey key, TValue value) 
        where TKey : notnull 
        where TCollection : ICollection<TValue>, new()
    {
        ref var addOrNullLeft = ref CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out var exists1);
        if (exists1)
            addOrNullLeft!.Add(value);
        else
            addOrNullLeft = [value];
    }
}