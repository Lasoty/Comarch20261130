namespace DotNet10ExamplesStarter.Examples.AsyncPatterns;

internal static class AsyncPatternsExample
{
    private static async Task<int> Total(Func<CancellationToken, Task<int>> first, Func<CancellationToken, Task<int>> second, 
        CancellationToken cancellationToken)
    {
        var left = first(cancellationToken);
        var right = second(cancellationToken);

        var values = await Task.WhenAll(left, right);
        var t2 = await left;
        return values.Sum();
    }

    public static async Task Run()
    {
        //Console.WriteLine(await Total(_ => Task.FromResult(20), _ => Task.FromResult(22), default));

        using var stop = new CancellationTokenSource();

        async Task<int> Wait(CancellationToken token)
        {
            await Task.Delay(Timeout.Infinite, stop.Token);
            return 0;
        }

        var pending = Total(Wait, Wait, stop.Token);
        stop.Cancel();

        try
        {
            await pending;
        }
        catch (OperationCanceledException ex)
        {
            Console.WriteLine("Operacja została przerwana.");
        }
    }
}
