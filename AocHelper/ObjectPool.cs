using Microsoft.Extensions.ObjectPool;

namespace AocHelper;

public class DictionaryPoolPolicy<TKey, TValue> : PooledObjectPolicy<Dictionary<TKey, TValue>>
    where TKey : notnull
{
    public override Dictionary<TKey, TValue> Create()
    {
        return new Dictionary<TKey, TValue>();
    }

    public override bool Return(Dictionary<TKey, TValue> dictionary)
    {
        dictionary.Clear();
        return true;
    }
}

public class HashSetPoolPolicy<TKey> : PooledObjectPolicy<HashSet<TKey>>
    where TKey : notnull
{
    public override HashSet<TKey> Create()
    {
        return new HashSet<TKey>();
    }

    public override bool Return(HashSet<TKey> hashSet)
    {
        hashSet.Clear();
        return true;
    }
}

// Usage 
// private static readonly DefaultObjectPool<Dictionary<(int r, int c), char>>  Pool = new (
//     new DictionaryPoolPolicy<(int r, int c), char>(),
//     maximumRetained: 10000
// );
// 
// and then
//
// var dict = Pool.Get();
//
// try
// {
//     dict[key] = values;
//     do other database stuff
// }
// finally
// {
//     Pool.Return(dict);
// }

public static class DictionaryPool<TKey, TValue>
    where TKey : notnull
{
    private static readonly ObjectPool<Dictionary<TKey, TValue>> Pool = new DefaultObjectPool<Dictionary<TKey, TValue>>(new DictionaryPoolPolicy<TKey, TValue>(), maximumRetained: 10000);

    public static Dictionary<TKey, TValue> Rent()
    {
        return Pool.Get();
    }

    public static void Return(Dictionary<TKey, TValue> dictionary)
    {
        Pool.Return(dictionary);
    }
}
