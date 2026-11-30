namespace DotNet10ExamplesStarter.Examples.GenericTypes;

internal static class GenericTypesExample
{
    public static void Run()
    {
        var buffer = new MyGenericArray<string>(3);
        buffer.Add("C#");
        buffer.Add(".NET");
        buffer.Add("10");

        var left = 10;
        var right = 20;
        Swap(ref left, ref right);

        NumberChange<decimal> gross = amount => amount * 1.23m;

        IRepository<Person> repo = new InMemoryRepository<Person>();
        repo.Add(new Person("Leszek", 40, true));

        MyClass cls = new MyClass(new InMemoryRepository<Person>());

        Console.WriteLine($"buffer[1]: {buffer[1]}, Swap={left}/{right}, brutto={gross(100):0.00}, repo={repo.GetAll().Count}");
    }

    private delegate T NumberChange<T>(T value);

    private static void Swap<T>(ref T first, ref T second) => (first, second) = (second, first);


    private sealed class MyGenericArray<T>(int capacity)
    {
        private readonly T[] _items = new T[capacity];
        private int _count = 0;

        public void Add(T item) => _items[_count++] = item;
        public T this[int index] => _items[index];
    }

    private sealed class InMemoryRepository<T> : IRepository<T> where T : class
    {
        private readonly List<T> _items = [];
        public void Add(T item)
        {
            _items.Add(item);
        }

        public IReadOnlyList<T> GetAll()
        {
            return _items;
        }
    }

    interface IRepository<T> where T : class
    {
        void Add(T item);
        IReadOnlyList<T> GetAll();
    }

    class MyClass
    {
        public MyClass(IRepository<Person> repo)
        {
            repo.Add(new Person("Leszek", 40, true));
        }
    }
}



public sealed record Person(string Name, int Age, bool CanCode);
