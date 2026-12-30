using System;

namespace C50_GSat_Adv1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 & Q2

            Console.WriteLine("========== Q1 & Q2 ==========");

            Container<int> number = new Container<int>();
            number.Add(100);
            Console.WriteLine(number.Get());

            Container<string> name = new Container<string>();
            name.Add("Mohamed Eid");
            Console.WriteLine(name.Get());

            #endregion
            #region Q3

            Console.WriteLine("========== Q3 ==========");

            Pair<int, string> pair = new Pair<int, string>(1, "Mohamed Eid");

            Console.WriteLine($"Key: {pair.Key}");
            Console.WriteLine($"Value: {pair.Value}");

            #endregion
            #region Q4

            Console.WriteLine("========== Q4 ==========");

            int a = 10;
            int b = 20;

            Console.WriteLine($"Before Swap: a = {a}, b = {b}");

            GenericMethods.Swap(ref a, ref b);

            Console.WriteLine($"After Swap: a = {a}, b = {b}");

            #endregion

            #region Q5

            Console.WriteLine("========== Q5 ==========");

            int[] numbers = { 10, 50, 30, 90, 20 };

            int max = GenericMethods.FindMax(numbers);

            Console.WriteLine($"Maximum Value: {max}");

            #endregion
            #region Q6

            Console.WriteLine("========== Q6 ==========");

            IRepository<string> repository = new Repository<string>();

            repository.Push("Bilal");
            repository.Push("Ahmed");
            repository.Push("Mohamed");

            Console.WriteLine($"Top Item: {repository.Peek()}");

            Console.WriteLine($"Removed Item: {repository.Pop()}");

            Console.WriteLine($"New Top Item: {repository.Peek()}");

            #endregion
            #region Q7

            Console.WriteLine("========== Q7 ==========");

            GenericConstraints.DisplayValue(100);
            GenericConstraints.DisplayValue(25.5);

            #endregion

            #region Q8

            Console.WriteLine("========== Q8 ==========");

            GenericConstraints.DisplayReference("Mohamed Eid");

            #endregion

            #region Q9

            Console.WriteLine("========== Q9 ==========");

            Dog dog = GenericConstraints.CreateObject<Dog>();

            Console.WriteLine($"Object Created: {dog.Name}");

            #endregion

            #region Q10

            Console.WriteLine("========== Q10 ==========");

            bool result = GenericConstraints.IsGreater(50, 20);

            Console.WriteLine($"Is 50 greater than 20? {result}");

            #endregion

            #region Q11

            Console.WriteLine("========== Q11 ==========");

            GenericConstraints.DisplayAnimal(dog);

            #endregion

            #region Q12

            Console.WriteLine("========== Q12 ==========");

            GenericConstraints.CreateAndTrain<Dog>();

            #endregion
            #region Q13

            Console.WriteLine("========== Q13 ==========");

            Console.WriteLine($"Default int: {DefaultValues.GetDefault<int>()}");

            Console.WriteLine($"Default double: {DefaultValues.GetDefault<double>()}");

            Console.WriteLine($"Default bool: {DefaultValues.GetDefault<bool>()}");

            Console.WriteLine($"Default string: {DefaultValues.GetDefault<string>() ?? "null"}");

            #endregion
            #region Q14

            Console.WriteLine("========== Q14 ==========");

            SafeList<int> safeList = new SafeList<int>();

            safeList.Add(10);
            safeList.Add(20);
            safeList.Add(30);

            Console.WriteLine($"Valid Index: {safeList.Get(1)}");
            Console.WriteLine($"Invalid Index: {safeList.Get(10)}");
            Console.WriteLine($"Negative Index: {safeList.Get(-1)}");

            #endregion
            #region Q15

            Console.WriteLine("========== Q15 ==========");

            IProducer<Dog> dogProducer = new DogProducer();

            IProducer<Animal> animalProducer = dogProducer;

            Animal animal = animalProducer.Get();

            Console.WriteLine($"Covariance: {animal.Name}");

            #endregion

            #region Q16

            Console.WriteLine("========== Q16 ==========");

            IConsumer<Animal> animalConsumer = new AnimalConsumer();

            IConsumer<Dog> dogConsumer = animalConsumer;

            dogConsumer.Accept(new Dog());

            #endregion

            #region Q17

            Console.WriteLine("========== Q17 ==========");

            Console.WriteLine("Covariance: Derived to Base (out)");

            Console.WriteLine("Contravariance: Base to Derived (in)");

            #endregion
            #region Q18

            Console.WriteLine("========== Q18 ==========");

            Counter<int> counter1 = new Counter<int>();
            Counter<int> counter2 = new Counter<int>();
            Counter<int> counter3 = new Counter<int>();

            Counter<string> counter4 = new Counter<string>();
            Counter<string> counter5 = new Counter<string>();

            Console.WriteLine($"Integer Counter: {Counter<int>.Count}");

            Console.WriteLine($"String Counter: {Counter<string>.Count}");

            #endregion
            #region Q19

            Console.WriteLine("========== Q19 ==========");

            IntContainer intContainer = new IntContainer();

            intContainer.Add(100);

            Console.WriteLine($"Integer Value: {intContainer.Get()}");

            CustomContainer<string> stringContainer = new CustomContainer<string>();

            stringContainer.Add("Mohamed Eid");

            Console.WriteLine($"String Value: {stringContainer.Get()}");

            #endregion
            #region Q20

            Console.WriteLine("========== Q20 ==========");

            Cache<int, string> cache = new Cache<int, string>();

            // Add
            cache.Add(1, "Eid");
            cache.Add(2, "Ahmed");

            Console.WriteLine("Items Added Successfully.");

            // Get
            Console.WriteLine($"First Item: {cache.Get(1)}");
            Console.WriteLine($"Second Item: {cache.Get(2)}");

            // Contains
            Console.WriteLine($"Contains Key 1: {cache.Contains(1)}");

            // Remove
            cache.Remove(1);

            Console.WriteLine($"After Removing Key 1: {cache.Contains(1)}");

            // Expiration
            cache.Add(3, "Mohamed", 2);

            Console.WriteLine($"Before Expiration: {cache.Get(3)}");

            Console.WriteLine("Waiting for expiration...");

            System.Threading.Thread.Sleep(3000);

            Console.WriteLine($"After Expiration: {cache.Contains(3)}");

            #endregion
        }
    }
}