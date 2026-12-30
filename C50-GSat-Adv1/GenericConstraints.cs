using System;

namespace C50_GSat_Adv1
{
    public static class GenericConstraints
    {
        #region Q7

        // Q7: What is the 'struct' constraint?
        // Write an example.

        // The struct constraint ensures that T must be
        // a non-nullable value type such as int, double,
        // bool, or char.

        public static void DisplayValue<T>(T value) where T : struct
        {
            Console.WriteLine($"Value: {value}");
        }

        #endregion
        #region Q8

        // Q8: What is the 'class' constraint?
        // Write an example.

        // The class constraint ensures that T must be
        // a reference type such as string, an array,
        // or a user-defined class.

        public static void DisplayReference<T>(T value) where T : class
        {
            Console.WriteLine($"Reference Value: {value}");
        }

        #endregion
        #region Q9

        // Q9: What is the 'new()' constraint?
        // Write an example.

        // The new() constraint ensures that T must have
        // a public parameterless constructor and cannot
        // be an abstract class.

        public static T CreateObject<T>() where T : new()
        {
            return new T();
        }

        #endregion
        #region Q10

        // Q10: What is the interface constraint?
        // Write an example.

        // The interface constraint ensures that T must
        // implement a specific interface.

        public static bool IsGreater<T>(T first, T second)
            where T : IComparable<T>
        {
            return first.CompareTo(second) > 0;
        }

        #endregion
        #region Q11

        // Q11: What is the base class constraint?
        // Write an example.

        // The base class constraint ensures that T must be
        // the specified base class or a class derived from it.

        public static void DisplayAnimal<T>(T animal) where T : Animal
        {
            Console.WriteLine($"Animal Name: {animal.Name}");
            animal.Eat();
        }

        #endregion
        #region Q12

        // Q12: How do you apply multiple constraints?
        // Write an example.

        // Multiple constraints are applied using the where
        // keyword and separating constraints with commas.
        // The new() constraint must be placed last.

        public static void CreateAndTrain<T>()
            where T : Animal, ITrainable, new()
        {
            T animal = new T();

            Console.WriteLine($"Animal Name: {animal.Name}");
            animal.Eat();
            animal.Train();
        }

        #endregion
    }
}