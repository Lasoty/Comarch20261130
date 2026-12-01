namespace DotNet10ExamplesStarter.Examples.CollectionArguments;

internal static class CollectionArgumentsExample
{
    private static HashSet<string> Tags(params string[] labels)
    {
        HashSet<string> tags = [with(StringComparer.Ordinal), ..labels];
        return tags;
    }


    public static Task Run()
    {
        Console.WriteLine(string.Join(", ", Tags("NET", "net", "SQL")));
        return Task.CompletedTask;
    }
}
