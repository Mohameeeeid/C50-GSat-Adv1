using System;
using System.Collections.Generic;

namespace C50_GSat_Adv1
{
    public class Repository<T> : IRepository<T>
    {
        private Stack<T> items = new Stack<T>();

        public void Push(T item)
        {
            items.Push(item);
        }

        public T Pop()
        {
            return items.Pop();
        }

        public T Peek()
        {
            return items.Peek();
        }
    }
}