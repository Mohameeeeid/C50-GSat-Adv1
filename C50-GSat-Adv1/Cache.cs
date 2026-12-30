using System;
using System.Collections.Generic;

namespace C50_GSat_Adv1
{
    #region Q20

    // Q20: Create a generic Cache<TKey, TValue>
    // with Add, Get, Remove, Contains and expiration support.

    public class Cache<TKey, TValue> where TKey : notnull
    {
        private Dictionary<TKey, (TValue Value, DateTime? Expiration)>
            items = new();

        // Add an item to the cache
        public void Add(TKey key, TValue value, int? seconds = null)
        {
            DateTime? expiration = null;

            if (seconds.HasValue)
            {
                expiration = DateTime.UtcNow.AddSeconds(seconds.Value);
            }

            items[key] = (value, expiration);
        }

        // Get an item from the cache
        public TValue? Get(TKey key)
        {
            if (Contains(key))
            {
                return items[key].Value;
            }

            return default(TValue);
        }

        // Remove an item from the cache
        public bool Remove(TKey key)
        {
            return Contains(key) && items.Remove(key);
        }

        // Check if an item exists and is not expired
        public bool Contains(TKey key)
        {
            if (!items.ContainsKey(key))
            {
                return false;
            }

            var item = items[key];

            if (item.Expiration.HasValue &&
                DateTime.UtcNow >= item.Expiration.Value)
            {
                items.Remove(key);
                return false;
            }

            return true;
        }
    }

    #endregion
}