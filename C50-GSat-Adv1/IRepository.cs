namespace C50_GSat_Adv1
{
    // Q6: What is a generic interface?
    // Write IRepository<T>.

    // A generic interface defines a common contract
    // that works with different data types.

    public interface IRepository<T>
    {
        void Push(T item);

        T Pop();

        T Peek();
    }
}