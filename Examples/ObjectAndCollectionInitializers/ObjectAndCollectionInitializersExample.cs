namespace DotNet10ExamplesStarter.Examples.ObjectAndCollectionInitializers;

internal static class ObjectAndCollectionInitializersExample
{
    public static void Run()
    {
        Cat cat = new() { Name = "Fluffy", Age = 10 };
        List<Cat> cats = [cat, new() { Age = 14, Name = "Kitek"}];
        Dictionary<int, string> names = new() { [7] = "seven", [9] = "nine" };

        Console.WriteLine($"{cats.Count} koty, key 7 = {names[7]}");
    }
}

public sealed record Cat
{
    public string Name { get; init; } = "";
    public int Age { get; init; }
}