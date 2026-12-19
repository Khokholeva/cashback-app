using System;
using System.Collections.Generic;
using System.Text;

namespace cashback_maui.Extensions
{
    public static class DictionaryExtensions
    {
        public static bool IsDictEqualTo<TKey, TValue>(
            this IDictionary<TKey, TValue> first,
            IDictionary<TKey, TValue> second)
            where TKey : notnull
        {
            if (ReferenceEquals(first, second))
                return true;

            if (first is null || second is null || first.Count != second.Count)
                return false;

            return first.All(pair =>
                second.TryGetValue(pair.Key, out var value) &&
                EqualityComparer<TValue>.Default.Equals(pair.Value, value));
        }
    }
}
