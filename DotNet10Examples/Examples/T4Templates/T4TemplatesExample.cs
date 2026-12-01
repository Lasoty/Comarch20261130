namespace DotNet10ExamplesStarter.Examples.T4Templates;

internal static class T4TemplatesExample
{
    public static Task Run()
    {
        var flag  = Access.Read | Access.Write;

        Console.WriteLine($"Access: {flag}");
        return Task.CompletedTask;
    }
}
