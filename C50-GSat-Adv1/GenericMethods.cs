using System;

namespace C50_GSat_Adv1
{
    public static class GenericMethods
    {
        #region Q4

        // Q4: What is a generic method? Write Swap<T> method.

        // A generic method is a method that uses type parameters
        // to work with different data types using the same code.

        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        #endregion

        #region Q5

        // Q5: Write a generic method FindMax<T>
        // that finds the maximum value.

        public static T FindMax<T>(T[] array) where T : IComparable<T>
        {
            if (array == null || array.Length == 0)
            {
                throw new ArgumentException("Array cannot be empty.");
            }

            T max = array[0];

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i].CompareTo(max) > 0)
                {
                    max = array[i];
                }
            }

            return max;
        }

        #endregion
    }
}