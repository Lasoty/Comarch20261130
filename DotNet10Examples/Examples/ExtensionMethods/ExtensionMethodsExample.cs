namespace DotNet10ExamplesStarter.Examples.ExtensionMethods;

internal static class ExtensionMethodsExample
{
    public static int WordCount(this string text) =>
        text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    extension(string s)
    {
        public bool IsBlank => string.IsNullOrWhiteSpace(s);
        public string Caption() => s.Trim().ToUpper();
    }

    public static Task Run()
    {
        const string title = " zaawansowany .NET ";
        Console.WriteLine($"Pusta: {" ".IsBlank}; słowa: {title.WordCount()}; {title.Caption()}");
        return Task.CompletedTask;
    }
}