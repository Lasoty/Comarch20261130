namespace DotNet10ExamplesStarter.Examples.ObjectAndCollectionInitializers;

internal static class ObjectAndCollectionInitializersExample
{
    public static Task Run()
    {
        int[] middle = [2,3];
        int[] all = [1, ..middle, 4];
        Console.WriteLine(string.Join(", ", all));

        List<int> manual = [1];
        manual.AddRange(middle);
        manual.Add(4);

        Console.WriteLine(string.Join(", ", manual));
        return Task.CompletedTask;
    }
}
