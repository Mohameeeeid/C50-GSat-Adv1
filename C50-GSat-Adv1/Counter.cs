using System;

namespace C50_GSat_Adv1
{
    #region Q18

    // Q18: How do static members work in generic types?

    // Each closed generic type has its own copy
    // of static fields.

    // Counter<int> and Counter<string> have
    // separate static counters.

    public class Counter<T>
    {
        public static int Count { get; private set; }

        public Counter()
        {
            Count++;
        }
    }

    #endregion
}