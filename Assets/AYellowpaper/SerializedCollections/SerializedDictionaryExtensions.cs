using System;
using System.Collections.Generic;

namespace AYellowpaper.SerializedCollections;

public static class SerializedDictionaryExtensions
{
    public static TValue GetOrAdd<TKey, TValue>(
        this SerializedDictionary<TKey, TValue> dict, 
        TKey key, 
        Func<TValue> valueFactory)
    {
        if (dict.TryGetValue(key, out var value)) return value;
        value = valueFactory();
        dict[key] = value; // Calls SerializedDictionary's indexer to keep Inspector synced
        return value;
    }
    
    public static TValue GetOrAdd<TKey, TValue>(
        this Dictionary<TKey, TValue> dict, 
        TKey key, 
        Func<TValue> valueFactory)
    {
        if (dict.TryGetValue(key, out var value)) return value;
        value = valueFactory();
        dict[key] = value; // Calls SerializedDictionary's indexer to keep Inspector synced
        return value;
    }

}