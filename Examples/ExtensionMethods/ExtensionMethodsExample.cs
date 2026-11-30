namespace DotNet10ExamplesStarter.Examples.ExtensionMethods;

internal static class ExtensionMethodsExample
{
    public static void Run()
    {
        string s = "Ala ma kota. Kot ma Alę?";
        Console.WriteLine($"Zdanie ma {s.WordCount()} słów.");
    }
}

public static class StringExtensions
{
    public static int WordCount(this string text)
    {
        int count = 0;

        if (!string.IsNullOrEmpty(text))
        {
            count = text.Split([' ', '.', '?', '!'], StringSplitOptions.RemoveEmptyEntries).Length;
        }
        return count;
    }
}
