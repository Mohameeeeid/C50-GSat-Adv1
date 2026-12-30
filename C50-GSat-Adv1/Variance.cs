using System;

namespace C50_GSat_Adv1
{
    #region Q15

    // Q15: What is covariance? Explain the 'out' keyword.

    // Covariance allows a more derived type to be used
    // where a less derived type is expected.
    // The 'out' keyword is used for output types.

    public interface IProducer<out T>
    {
        T Get();
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog Get()
        {
            return new Dog();
        }
    }

    #endregion

    #region Q16

    // Q16: What is contravariance? Explain the 'in' keyword.

    // Contravariance allows a less derived type to be used
    // where a more derived type is expected.
    // The 'in' keyword is used for input types.

    public interface IConsumer<in T>
    {
        void Accept(T item);
    }

    public class AnimalConsumer : IConsumer<Animal>
    {
        public void Accept(Animal item)
        {
            Console.WriteLine($"Animal Name: {item.Name}");
        }
    }

    #endregion

    #region Q17

    // Q17: What is the difference between covariance
    // and contravariance?

    // Covariance:
    // 1. Uses the 'out' keyword.
    // 2. Used for output types.
    // 3. Converts IProducer<Dog> to IProducer<Animal>.

    // Contravariance:
    // 1. Uses the 'in' keyword.
    // 2. Used for input types.
    // 3. Converts IConsumer<Animal> to IConsumer<Dog>.

    #endregion
}