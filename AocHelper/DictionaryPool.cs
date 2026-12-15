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