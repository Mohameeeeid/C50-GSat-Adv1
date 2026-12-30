using System;
using System.Collections.Generic;

namespace C50_GSat_Adv1
{
    #region Q14

    // Q14: Write a SafeList<T> that returns default
    // when the index is invalid.

    public class SafeList<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T? Get(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                return default(T);
            }

            return items[index];
        }
    }

    #endregion
}