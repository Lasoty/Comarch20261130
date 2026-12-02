namespace DotNet10ExamplesStarter.Examples.Ranges;

internal static class RangesExample
{
    public static async Task Run()
    {
        int[] source = [1, 2, 3, 4];
        int[] copy = source[1..];

        Span<int> span = source.AsSpan()[1..^1];
        copy[0] = 20;
        span[0] = 99;

        Console.WriteLine($"Kopia {string.Join(", ", copy)}");
        Console.WriteLine($"Tablica {string.Join(", ", source)}");
    }
}
