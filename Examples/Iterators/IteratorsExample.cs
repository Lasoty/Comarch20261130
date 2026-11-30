namespace DotNet10ExamplesStarter.Examples.Iterators;

internal static class IteratorsExample
{
    public static void Run()
    {
        Console.WriteLine(string.Join(", ", Fibonacci(7)));
        var root = new Node("root", new Node("left"),  new Node("right", new Node("leaf")));
        Console.WriteLine(string.Join(" -> ", root.DepthFirst()));
    }
    private static IEnumerable<int> Fibonacci(int count)
    {
        var a = 0;
        var b = 1;

        for (var i = 0; i < count; i++)
        {
            yield return a;
            (a, b) = (b, a + b);
        }
    }

    private sealed record Node(string Name, params Node[] Children)
    {
        public IEnumerable<string> DepthFirst()
        {
            yield return Name;

            foreach (var child in Children)
            {
                foreach (var name in child.DepthFirst())
                {
                    yield return name;
                }
            }
        }
    }
}


