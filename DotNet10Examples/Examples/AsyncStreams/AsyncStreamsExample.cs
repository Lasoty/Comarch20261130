using System.Runtime.CompilerServices;

namespace DotNet10ExamplesStarter.Examples.AsyncStreams;

internal static class AsyncStreamsExample
{
    internal static class AsyncStreamExample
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
    }

    public static async Task Run()
    {
        using var cts = new CancellationTokenSource();
        try
        {
            await foreach (var item in AsyncStreamExample.Numbers(cts.Token))
            {
                Console.Write($"{item} ");

                if (item > 10)
                    cts.Cancel();
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Operacja zosta³a przerwana.");
        }
    }
}
