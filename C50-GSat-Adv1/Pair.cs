using System;

namespace C50_GSat_Adv1
{
    // Q3: What are multiple type parameters?
    // Write Pair<TKey, TValue>.

    // Multiple type parameters allow a generic class
    // to work with more than one data type at the same time.

    public class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
}