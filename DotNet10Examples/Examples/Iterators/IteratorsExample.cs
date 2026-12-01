namespace DotNet10ExamplesStarter.Examples.Iterators;

internal static class IteratorsExample
{
    internal static IEnumerable<int> Counted(Action onRead)
    {
        for (int n = 1; ; n++)
        {
            onRead();
            yield return n;
        }
    }

    public static Task Run()
    {
        int reads = 0;
        var source = Counted(() => reads++);

        var query = source.Where(n => n % 2 == 0).Take(2);
        Console.WriteLine($"Przed: {reads}");
        var values = query.ToArray();
        Console.WriteLine($"Wynik: {string.Join(", ", values)}");
        Console.WriteLine($"Pobrania: {reads}");
        return Task.CompletedTask;
    }
}
