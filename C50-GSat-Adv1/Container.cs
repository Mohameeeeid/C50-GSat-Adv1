using System;

namespace C50_GSat_Adv1
{
    // Q1: What is a generic class? Why use generics?

    // A generic class is a class that uses a type parameter
    // to work with different data types.

    // Advantages of Generics:
    // 1. Code Reusability.
    // 2. Type Safety.
    // 3. Better Performance.
    // 4. Reduce Code Duplication.

    // Q2: Write a generic class Container<T>
    // with Add and Get methods.

    public class Container<T>
    {
        private T item = default!;

        public void Add(T value)
        {
            item = value;
        }

        public T Get()
        {
            return item;
        }
    }
}