namespace DotNet10ExamplesStarter.Examples.SpanParameters;

internal static class SpanParametersExample
{
    internal static int Sum(params ReadOnlySpan<int> values)
    {
        int total = 0;
        foreach (var value in values) total += value;
        return total;
    }

    public static async Task Run()
    {
        int[] data = [1, 2, 3, 4];
        Console.WriteLine(Sum(2,3,4));
        Console.WriteLine(Sum(data.AsSpan()[1..]));
    }
}
