using System;

namespace C50_GSat_Adv1
{
    public class Animal
    {
        public string Name { get; set; } = "Buddy";

        public void Eat()
        {
            Console.WriteLine("Animal is eating.");
        }
    }

    public interface ITrainable
    {
        void Train();
    }

    public class Dog : Animal, ITrainable
    {
        public void Train()
        {
            Console.WriteLine("Dog is training.");
        }
    }
}