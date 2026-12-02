using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace DotNet10ExamplesStarter.Examples.JsonLines;

internal static class JsonLinesExample
{
    internal static async IAsyncEnumerable<int> Numbers(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        for (int i = 0; i < 30; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Yield();
            yield return i;
        }
    }

    private static async Task<string> Serialize(bool lines)
    {
        using var output = new MemoryStream();
        await JsonSerializer.SerializeAsyncEnumerable(output, Numbers(), lines);

        return Encoding.UTF8.GetString(output.ToArray());
    }

    public static async Task Run()
    {
        Console.WriteLine($"Tablica: {await Serialize(false)}");
        Console.WriteLine($"JSON Lines: {await Serialize(true)}");
    }

}
